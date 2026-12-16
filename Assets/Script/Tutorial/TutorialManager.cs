using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using TMPro;

public class TutorialManager : MonoBehaviour
{
    [Header("参照(シーン内オブジェクト)")]
    [SerializeField] private Transform player;     //プレイヤー
    [SerializeField] private Camera playerCamera;  //射撃の狙いに使うカメラ
    [SerializeField] private Transform rescueNpc;  //救助される仲間NPC
    [SerializeField] private Transform goalPoint;  //ゴール地点
    [SerializeField] private NPCDown rescueNpcDown;//救助するNPCのダウン状態
    [SerializeField] private string rescueGuideMessage = "Aボタンを長押しして救助する"; //蘇生中に出す案内

    [Header("表示を切り替える")]
    [SerializeField] private GameObject[] hideDuringTutorial;  //チュートリアル中ずっと隠す
    [SerializeField] private GameObject[] phase2Objects;       //フェーズ2で出す(ゾンビの板)
    [SerializeField] private GameObject[] phase3Objects;       //フェーズ3で出す(救助NPC)

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI phaseTitleText;   //画面上部のタイトル
    [SerializeField] private TextMeshProUGUI[] missionTexts;   //ミッションの表示
    [SerializeField] private TextMeshProUGUI promptText;       //蘇生ボタンへの案内
    [SerializeField] private CanvasGroup fadePanel;            //暗転用の黒パネル
    [SerializeField] private TextMeshProUGUI messageText;      //「数日後」等の文字
    [SerializeField] private Color normalColor = Color.white;  //ミッション未達成の色
    [SerializeField] private Color clearColor = Color.green;   //ミッション達成した色

    [Header("ミッションの条件")]
    [SerializeField] private float walkTime = 1.5f;            //歩き続ける時間
    [SerializeField] private float lookTime = 1.0f;            //カメラを動かし続ける時間
    [SerializeField] private float aimTime = 0.5f;             //銃を構える時間
    [SerializeField] private int targetShotCount = 3;          //撃つ回数
    [SerializeField] private bool countOnlyHit = true;         //ゾンビの板に当たった弾の数だけ数える
    [SerializeField] private float maxShotDistance = 50.0f;    //弾が届く距離
    [SerializeField] private float approachDistance = 3.0f;    //NPCに近づいたと判定する距離
    [SerializeField] private float goalRadius = 1.0f;          //目的地に着いたと判定する距離

    [Header("演出")]
    [SerializeField] private float clearDelay = 1.0f;          //緑になってから次のミッションに進むまでの時間
    [SerializeField] private float phaseInterval = 1.0f;       //フェーズ間の待ち時間
    [SerializeField] private float fadeTime = 1.0f;            //暗転にかかる時間
    [SerializeField] private float textFadeTime = 1.0f;        //文字のフェード秒数
    [SerializeField] private float textHoldTime = 2.0f;        //文字を表示させる時間
    [SerializeField] private string daysLaterMessage = "数日後";
    [SerializeField] private string requestMessage = "1本の救助要請を受けた";
    [SerializeField] private string loadSceneName = "LoadScene";  //ロードのシーンの名前
    [SerializeField] private AudioSource seSource;             //SEを鳴らす
    [SerializeField] private AudioClip clearSe;                //ミッション達成時のSE

    [Header("イベント")]
    [SerializeField] private MonoBehaviour[] disableOnEnd;  //終了演出中に止めたいスクリプト

    private int missionCount;  //今表示しているミッションの数

    private void Start()
    {
        if (playerCamera == null)
        {
            playerCamera = Camera.main;
        }

        if(rescueNpcDown == null && rescueNpc != null)
        {
            rescueNpcDown = rescueNpc.GetComponentInChildren<NPCDown>();
        }

        //最初は必要なもの以外を隠す
        SetActiveAll(hideDuringTutorial, false);
        SetActiveAll(phase2Objects, false);
        SetActiveAll(phase3Objects, false);

        ClearMissions();
        phaseTitleText.text = "";
        promptText.gameObject.SetActive(false);
        fadePanel.alpha = 0.0f;
        messageText.alpha = 0.0f;

        StartCoroutine(TutorialFlow());
    }

    //全体の流れ
    private IEnumerator TutorialFlow()
    {
        //フェーズ1:操作
        ShowPhase("操作確認");
        yield return RunMission("左スティック:歩く", WaitWalk());
        yield return RunMission("右スティック:カメラを動かす", WaitLook());
        yield return RunMission("LT(ZL):銃を構える", WaitAim());
        yield return RunMission("RT(ZR):銃を撃つ", WaitFire());
        yield return new WaitForSeconds(phaseInterval);

        //フェーズ2:ゾンビの板を撃つ
        ShowPhase("ゾンビの板を撃つ");
        SetActiveAll(phase2Objects, true);
        yield return RunShootBoards();
        SetActiveAll(phase2Objects, false);
        yield return new WaitForSeconds(phaseInterval);

        //フェーズ3:救助
        ShowPhase("救助訓練");
        SetActiveAll(phase3Objects, true);
        yield return null;      
        yield return RunMission("包帯を取り、座り込んでいる人に近づく", WaitApproach());
        yield return RunMission("Xボタンを押してから→Aボタンを長押して蘇生をする", WaitRevive());
        yield return RunMission("救助した人を車まで連れて行く", WaitGoal());
        yield return new WaitForSeconds(phaseInterval);

        //終了演出
        yield return EndingFlow();
    }

    //ミッション待ちの処理
    //歩き続けた時間
    private IEnumerator WaitWalk()
    {
        float time = 0.0f;
        while(time < walkTime)
        {
            if(TutorialInput.IsMoveing())
            {
                time += Time.deltaTime;
            }
            yield return null;
        }
    }

    //カメラを動かした時間
    private IEnumerator WaitLook()
    {
        float time = 0.0f;
        while (time < lookTime)
        {
            if (TutorialInput.LookDelta() > 1.0f)
            {
                time += Time.deltaTime;
            }
            yield return null;
        }
    }

    //銃を構えた時間
    private IEnumerator WaitAim()
    {
        float time = 0.0f;
        while (time < aimTime)
        {
            if (TutorialInput.IsAiming())
            {
                time += Time.deltaTime;
            }
            yield return null;
        }
    }

    //銃を構えた状態で1回撃つまで待つ
    private IEnumerator WaitFire()
    {
        while (!(TutorialInput.IsAiming() && TutorialInput.FirePressed()))
        {
            yield return null;
        }
    }

    //ゾンビの板を既定の回数撃つまで待つ
    private IEnumerator RunShootBoards()
    {
        int index = AddMission(BoardText(0));
        int count = 0;

        while(count < targetShotCount)
        {
            if(TutorialInput.IsAiming() && TutorialInput.FirePressed())
            {
                bool hit = TryHitTarget();
                if(hit || !countOnlyHit)
                {
                    count++;
                    SetMissionText(index, BoardText(count));
                }
            }
            yield return null;
        }
        CompleteMission(index);
        yield return new WaitForSeconds(clearDelay);
    }

    private string BoardText(int count)
    {
        return "ゾンビの板を撃つ" +  count + "/" + targetShotCount;
    }

    //プレイヤーがNPCの近くに来るまで待つ
    private IEnumerator WaitApproach()
    {
        while(Vector3.Distance(player.position,rescueNpc.position) > approachDistance)
        {
            yield return null;
        }
    }

    //NPCを蘇生するまで待つ
    private IEnumerator WaitRevive()
    {
        if(rescueNpcDown == null)
        {
            yield break;
        }

        promptText.gameObject.SetActive(true);
        promptText.text = rescueGuideMessage;

        //救助ゲージが満タンになるまで待つ
        while(rescueNpcDown.IsDown)
        {
            yield return null;
        }
        promptText.gameObject.SetActive(false);
    }

    //NPCをゴールに連れて行くまで待つ
    private IEnumerator WaitGoal()
    {
        while(rescueNpc != null &&GetFlatDistance(rescueNpc.position, goalPoint.position) > goalRadius)
        {
            yield return null;
        }
    }

    //高さを無視した距離
    private float GetFlatDistance(Vector3 a, Vector3 b)
    {
        a.y = 0.0f;
        b.y = 0.0f;
        return Vector3.Distance(a, b);
    }

    //射撃判定
    //画面中央から真っ直ぐ飛ばして、最初に当たったものがゾンビの板なら命中
    private bool TryHitTarget()
    {
        Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0.0f));
        RaycastHit[] hits = Physics.RaycastAll(ray, maxShotDistance);
        System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

        foreach(RaycastHit hit in hits)
        {
            if(hit.collider.isTrigger) continue; //トリガーは無視

            if (hit.transform.IsChildOf(player)) continue;  //自分自身は無視

            TutorialTarget target = hit.collider.GetComponent<TutorialTarget>();
            if(target != null)
            {
                target.OnHit();
                return true;
            }
            return false;  //最初に当たったのがゾンビの板ではなかった
        }
        return false;
    }

    //ミッションUI
    //ミッションを1行追加して、条件を満たしたら色を緑色にして待つ
    private IEnumerator RunMission(string text, IEnumerator condition)
    {
        ClearMissions();
        int index = AddMission(text);
        yield return StartCoroutine(condition);
        CompleteMission(index);
        yield return new WaitForSeconds(clearDelay);
    }

    private void ShowPhase(string title)
    {
        ClearMissions();
        phaseTitleText.text = title;
    }

    private int AddMission(string text)
    {
        if(missionCount >= missionTexts.Length)
        {
            return -1;
        }

        TextMeshProUGUI textObj = missionTexts[missionCount];
        textObj.gameObject.SetActive(true);
        textObj.text = text;
        textObj.color = normalColor;
        missionCount++;
        return missionCount - 1;
    }

    private void SetMissionText(int index, string text)
    {
        if (index < 0) return;
        missionTexts[index].text = text;
    }

    private void CompleteMission(int index)
    {
        if (index < 0) return;
        missionTexts[index].color = clearColor;

        //達成のSEを鳴らす
        if(seSource != null && clearSe != null)
        {
            seSource.PlayOneShot(clearSe);
        }
    }

    private void ClearMissions()
    {
        foreach(TextMeshProUGUI textObj in missionTexts)
        {
            textObj.gameObject.SetActive(false);
        }
        missionCount = 0;
    }

    //終了演出
    private IEnumerator EndingFlow()
    {
        //ミッションの表示を消して、操作を止める
        ClearMissions();
        phaseTitleText.text = "";
        foreach(MonoBehaviour script in disableOnEnd)
        {
            script.enabled = false;
        }

        //暗転
        yield return FadeScreen(0.0f, 1.0f, fadeTime);

        //「数日後」→「1本の救助要請を受けた」と表示時は画面は暗いまま
        yield return ShowMessage(daysLaterMessage);
        yield return ShowMessage(requestMessage);

        //ロード画面へ
        SceneManager.LoadScene(loadSceneName);
    }

    //文字をフェードインしてから、少し見せてからフェードアウトする
    private IEnumerator ShowMessage(string text)
    {
        messageText.text = text;
        yield return FadeMessage(0.0f, 1.0f, textFadeTime);
        yield return new WaitForSeconds(textHoldTime);
        yield return FadeMessage(1.0f, 0.0f, textFadeTime);
        yield return new WaitForSeconds(0.5f);
    }

    private IEnumerator FadeScreen(float from, float to, float time)
    {
        float timer = 0.0f;
        while(timer < time)
        {
            timer += Time.deltaTime;
            fadePanel.alpha = Mathf.Lerp(from, to, timer / time);
            yield return null;
        }
        fadePanel.alpha = to;
    }

    private IEnumerator FadeMessage(float from, float to, float time)
    {
        float timer = 0.0f;
        while (timer < time)
        {
            timer += Time.deltaTime;
            messageText.alpha = Mathf.Lerp(from, to, timer / time);
            yield return null;
        }
        messageText.alpha = to;
    }

    //共通
    private void SetActiveAll(GameObject[] objects, bool active)
    {
        foreach(GameObject obj in objects)
        {
            obj.SetActive(active);
        }
    }
}


