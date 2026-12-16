using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using UnityEngine.Rendering.PostProcessing;
using TMPro;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using UnityEngine.EventSystems;

//設定画面の管理クラス
//解像度/FPS上限/感度/視点反転/視野角/明るさ/照準点/ミニマップ
public class SettingManager : MonoBehaviour
{
    //他のスクリプトからアクセスできるようにインスタンで参照する
    public static SettingManager Instance { get; private set; }

    [Header("画面・パフォーマンス")]
    [SerializeField] TMP_Dropdown resolutionDropdown;
    [SerializeField] Slider fpsSlider;

    [Header("操作")]
    [SerializeField] Slider sensitivityXSlider;
    [SerializeField] Slider sensitivityYSlider;
    [SerializeField] Toggle invertXToggle;  //左右反転
    [SerializeField] Toggle invertYToggle;  //上下反転

    [Header("グラフィック")]
    [SerializeField] Camera playerCamera;      //FOVの変更をするカメラ
    [SerializeField] Slider fovSlider;         //視野角Slider
    [SerializeField] Slider brightnessSlider;  //明るさを調整
    [SerializeField] PostProcessVolume postProcessVolume;

    [Header("UI表示")]
    [SerializeField] TMP_Dropdown crosshairDropdown;  //照準点の種類(点/十字)
    [SerializeField] Toggle minimapRotateToggle;      //ミニマップの回転させるかさせないか
    [SerializeField] TMP_Dropdown minimapSizeDropdown;//ミニマップの大きさ(小/中/大)

    [Header("開く・戻る")]
    [SerializeField] GameObject settingsPanel;       //設定画面のパネル
    [SerializeField] GameObject firstSelectedButton; //設定画面を開いた時に最初に選ぶボタン
    [SerializeField] GameObject defaultReturnPanel;  //戻り先の指定が無い時に戻るパネル
    [SerializeField] GameObject defaultReturnButton; //その時に選ぶボタン

    //設定画面を最後に閉じたフレーム(二重反応を防ぐため)
    public int LastClosedFrame { get; private set; } = -1;

    //スライダーを動かし、実際の値 = スライダーの値 / scaleになる
    private const float SensitivityScale = 10.0f;  //感度:1～50 → 0.1～5.0倍(0.1刻み)
    private const float FovScale = 2.0f;           //視野角:100～220 → 50.0 ～ 110.0度(刻み0.5)
    private const float BrightnessScale = 10.0f;   //明るさ: -20～20 → -2.0～2.0(刻み0.1)

    //解像度の候補リスト(Dropdownの番号と対応)
    private static readonly Vector2Int[] resolutionCandidates =
    {
        new Vector2Int(1024,576),
        new Vector2Int(1280,720),
        new Vector2Int(1600,900),
        new Vector2Int(1920,1080),
        new Vector2Int(2560,1440),
    };

    //起動時の解像度
    private static readonly Vector2Int defaultResolution = new Vector2Int(1920, 1080);

    //今選んでいる解像度
    private static Vector2Int currentSize = new Vector2Int(1920, 1080);

    //起動後に最初の解像度を適用済みか
    private static bool isResolutionInitialized = false;

    //Dropdownに並べている解像度
    private readonly List<Vector2Int> resolutionList = new List<Vector2Int>();

    private ColorGrading colorGrading;

    private GameObject returnPanel;    //戻り先パネル
    private GameObject returnButton;   //戻った時に選ぶボタン

    public const string FovPrefsKey = "Fov";
    public const string SensitivityXPrefsKey = "SensitivityX";
    public const string SensitivityYPrefsKey = "SensitivityY";
    public const string BrightnessPrefsKey = "BrightnessPostExposure";
    public const string InvertXPrefsKey = "InvertX";
    public const string InvertYPrefsKey = "InvertY";
    public const string CrosshairPrefsKey = "CrosshairStyle";
    public const string MinimapRotatePrefsKey = "MinimapRotate";
    public const string MinimapSizePrefsKey = "MinimapSize";

    //他のスクリプトが設定を読むための入口
    //感度:左右の倍率
    public static float GetSensitivityX()
    {
        return PlayerPrefs.GetFloat(SensitivityXPrefsKey, 1.0f);
    }

    //感度:上下の倍率
    public static float GetSensitivityY()
    {
        return PlayerPrefs.GetFloat(SensitivityYPrefsKey, 1.0f);
    }

    //視野角(保存が無い場合は渡された初期値を返す)
    public static float GetFov(float defaultValue)
    {
        return PlayerPrefs.GetFloat(FovPrefsKey, defaultValue);
    }

    //左右反転か
    public static bool GetInvertX()
    {
        return PlayerPrefs.GetInt(InvertXPrefsKey, 0) == 1;
    }

    //上下反転か
    public static bool GetInvertY()
    {
        return PlayerPrefs.GetInt(InvertYPrefsKey, 0) == 1;
    }

    //照準点の種類(0=点, 1=十字)
    public static int GetCrosshairStyle()
    {
        return PlayerPrefs.GetInt(CrosshairPrefsKey, 0);
    }

    //ミニマップの回転(初期段階では回転させない)
    public static bool GetMinimapRotate()
    {
        return PlayerPrefs.GetInt(MinimapRotatePrefsKey, 0) == 1;
    }

    //ミニマップの大きさ(0=小/1=中/2=大)
    public static int GetMinimapSize()
    {
        return PlayerPrefs.GetInt(MinimapSizePrefsKey, 0);
    }

    private void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        SetupResolution();   //解像度
        SetupFps();          //FPS制限
        SetupFov();          //視野角
        SetupBrightness();   //明るさ

        //感度
        SetupScaledSlider(sensitivityXSlider, SensitivityXPrefsKey, SensitivityScale, null);
        SetupScaledSlider(sensitivityYSlider, SensitivityYPrefsKey, SensitivityScale, null);
        

        //Toggle / Dropdownは、同じ形の共通メゾットでまとめて設定する
        SetupToggle(invertXToggle, InvertXPrefsKey, false);
        SetupToggle(invertYToggle, InvertYPrefsKey, false);
        SetupToggle(minimapRotateToggle, MinimapRotatePrefsKey, false);
        SetupDropdown(crosshairDropdown, CrosshairPrefsKey, 0);
        SetupDropdown(minimapSizeDropdown, MinimapSizePrefsKey, 1);
    }

    //解像度
    private void SetupResolution()
    {
        resolutionDropdown.ClearOptions();
        resolutionList.Clear();

        //モニターの大きさ
        int maxWidth = Display.main.systemWidth;
        int maxHeight = Display.main.systemHeight;

        var labels = new List<string>();
        foreach (Vector2Int size in resolutionCandidates)
        {
            if (size.x > maxWidth || size.y > maxHeight) continue;

            resolutionList.Add(size);
            labels.Add($"{size.x} x {size.y}");
        }

        //モニターが小さくて1つも入らない場合があれば、一番小さい候補だけ入れる
        if (resolutionList.Count == 0)
        {
            Vector2Int smallest = resolutionCandidates[0];
            resolutionList.Add(smallest);
            labels.Add($"{smallest.x} x {smallest.y}");
        }

        //起動後の初回だけ1920x1080を適用
        if(!isResolutionInitialized)
        {
            isResolutionInitialized = true;
            currentSize = resolutionList.Contains(defaultResolution)
                ? defaultResolution
                : resolutionList[resolutionList.Count - 1];
            ApplyResolution(currentSize);
        }

        //今選んでいる解像度をDropdownの初期設定にする
        int currentIndex = resolutionList.IndexOf(currentSize);
        if (currentIndex < 0)
        {
            currentIndex = 0;
        }

        resolutionDropdown.AddOptions(labels);
        resolutionDropdown.SetValueWithoutNotify(currentIndex);
        resolutionDropdown.RefreshShownValue();

        //Dropdownの選択が変わった時の処理
        resolutionDropdown.onValueChanged.AddListener(index =>
        {
            if (index < 0 || index >= resolutionList.Count)
            {
                return;
            }
            currentSize = resolutionList[index];
            ApplyResolution(currentSize);
        });
    }

    //解像度を適用する
    //モニターと同じサイズなら全画面でそれよりも小さい場合はウィンドウにする
    private void  ApplyResolution(Vector2Int size)
    {
        bool isMonitorSize = size.x == Display.main.systemWidth && size.y == Display.main.systemHeight;
        FullScreenMode mode = isMonitorSize ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
        Screen.SetResolution(size.x, size.y, mode);
    }

    //FPS制限
    private void SetupFps()
    {
        ApplyFps(fpsSlider.value);
        fpsSlider.onValueChanged.AddListener(ApplyFps);
    }

    private void ApplyFps(float value)
    {
        //VSyncが有効だとtargetFrameRateが無視されるため、必ずオフにする必要がある
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = Mathf.RoundToInt(value);
    }

    //視野角(FOV)
    private void SetupFov()
    {
        if (playerCamera == null) playerCamera = Camera.main;

        float fov = PlayerPrefs.GetFloat(FovPrefsKey, fovSlider.value);
        fovSlider.SetValueWithoutNotify(fov);
        ApplyFov(fov);

        fovSlider.onValueChanged.AddListener(value =>
        {
            ApplyFov(value);
            PlayerPrefs.SetFloat(FovPrefsKey, value); //保存

        });
    }

    private void ApplyFov(float value)
    {
        if (playerCamera == null) return;
        playerCamera.fieldOfView = value;
    }

    //明るさ
    private void SetupBrightness()
    {

        //プロファイルからColorGradingを取得
        if (postProcessVolume != null && postProcessVolume.profile != null)
        {
            postProcessVolume.profile.TryGetSettings(out colorGrading);
        }
        SetupScaledSlider(brightnessSlider, BrightnessPrefsKey, BrightnessScale, ApplyBrightness);
    }

    private void ApplyBrightness(float value)
    {
        if(colorGrading == null)
        {
            return;
        }
        //ポストエクスマネージャーで明るさの調整をする
        colorGrading.postExposure.overrideState = true;
        colorGrading.postExposure.value = value;
    }

    //細かい刻みのスライダーの共通設定
    //スライダーの値(整数)を実際の値に変換するためにscaleで割る
    private void SetupScaledSlider(Slider slider, string key, float scale, System.Action<float> apply)
    {
        if (slider == null)
        {
            return;
        }

        //保存債れた実際の値
        float real = PlayerPrefs.GetFloat(key, slider.value / scale);

        //変更イベントを出さずに、見た目だけで合わせる
        slider.SetValueWithoutNotify(Mathf.Round(real * scale));
        if(apply != null)
        {
             apply(real);
        }

        slider.onValueChanged.AddListener(value =>
        {
            float realValue = value / scale;
            if(apply != null)
            {
                apply(realValue);
            }
            PlayerPrefs.SetFloat(key, realValue); //保存
        });
    }

    //Toggleの共通設定
    private void SetupToggle(Toggle toggle, string key, bool defaultValue)
    {
        if(toggle == null)
        {
            return;
        }

        bool saved = PlayerPrefs.GetInt(key, defaultValue ? 1 : 0) == 1;
        toggle.SetIsOnWithoutNotify(saved); //変更イベントを出さずに見た目だけ合わせる

        toggle.onValueChanged.AddListener(isOn =>
        {
            PlayerPrefs.SetInt(key, isOn ? 1 : 0); //保存
        });
    }

    private void  SetupDropdown(TMP_Dropdown dropdown,string key, int defaultValue)
    {
        if(dropdown == null)
        {
            return;
        }

        //保存した番号が、項目数からはみ出していたら、範囲内に収める
        int saved = PlayerPrefs.GetInt(key, defaultValue);
        saved = Mathf.Clamp(saved, 0, dropdown.options.Count - 1);
        dropdown.SetValueWithoutNotify(saved);
        dropdown.RefreshShownValue();

        dropdown.onValueChanged.AddListener(index =>
        {
            PlayerPrefs.SetInt(key, index);
        });
    }

    //保存した設定を消して、初期値に戻す
    public static void ResetSavedSettings()
    {
        PlayerPrefs.DeleteKey(FovPrefsKey);
        PlayerPrefs.DeleteKey(SensitivityXPrefsKey);
        PlayerPrefs.DeleteKey(SensitivityYPrefsKey);
        PlayerPrefs.DeleteKey(BrightnessPrefsKey);
        PlayerPrefs.DeleteKey(InvertXPrefsKey);
        PlayerPrefs.DeleteKey(InvertYPrefsKey);
        PlayerPrefs.DeleteKey(CrosshairPrefsKey);
        PlayerPrefs.DeleteKey(MinimapRotatePrefsKey);
        PlayerPrefs.DeleteKey(MinimapSizePrefsKey);

        PlayerPrefs.Save();
    }

    //ゲーム終了時に呼び出される
    private void OnApplicationQuit()
    {
        ResetSavedSettings();
    }

    private void OnDisable()
    {
        //画面を離れるときに明るさを保存にする
        PlayerPrefs.Save();
    }

    //戻り先を指定して設定画面を開く(ポーズ画面から使う)
    public void Open(GameObject panel, GameObject button)
    {
        returnPanel = panel;
        returnButton = button;

        if (returnPanel != null)
        {
            returnPanel.SetActive(false);
        }

        settingsPanel.SetActive(true);
        Select(firstSelectedButton);
    }

    //戻り先なしで開く(タイトルから使う)
    public void Open()
    {
        Open(defaultReturnPanel, defaultReturnButton);
    }

    //設定画面のExitボタンに設定する
    public void OnExit()
    {
        settingsPanel.SetActive(false);
        LastClosedFrame = Time.frameCount;  //閉じたフレームを覚える

        if(returnPanel != null)
        {
            returnPanel.SetActive(true);
            Select(returnButton);
        }
    }

    //EventSystemで選択状態にする
    private void Select(GameObject target)
    {
        if (EventSystem.current == null || target == null) return;

        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(target);
    }
}
