using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickupGlow : MonoBehaviour
{
    [Header("--- 光らせるモデル ---")]
    [SerializeField] private MeshRenderer[] renderers; // 空なら、子から集める

    [Header("--- 色 ---")]
    [ColorUsage(false, true)] // HDR カラーピッカーにする(強さも、ここで決める)
    [SerializeField] private Color glowColor = new Color(2.5f, 1.8f, 0.2f);

    [Header("--- 点滅 ---")]
    [SerializeField] private float pulseSpeed = 2.5f;
    [SerializeField, Range(0f, 1f)] private float minBrightness = 0.35f; // いちばん暗いときの割合

    [Header("--- 補助の光(省略可) ---")]
    [SerializeField] private Light glowLight;
    [SerializeField] private float lightMaxIntensity = 1.5f;

    private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");
    private MaterialPropertyBlock block;

    private void Awake()
    {
        if (renderers == null || renderers.Length == 0)
            renderers = GetComponentsInChildren<MeshRenderer>();

        block = new MaterialPropertyBlock();

        // 発光を有効にする(マテリアルが黒のままでも、光るようになる)
        foreach (MeshRenderer r in renderers)
        {
            if (r == null) continue;
            foreach (Material m in r.materials) // この物専用のコピーになる
            {
                m.EnableKeyword("_EMISSION");
                m.globalIlluminationFlags &= ~MaterialGlobalIlluminationFlags.EmissiveIsBlack;
            }
        }
    }
   
    private void Update()
    {
        // 0〜1 をなめらかに往復する
        float wave = 0.5f + 0.5f * Mathf.Sin(Time.time * pulseSpeed);
        float k = Mathf.Lerp(minBrightness, 1f, wave);

        Color c = glowColor * k;

        foreach (MeshRenderer r in renderers)
        {
            if (r == null) continue;
            r.GetPropertyBlock(block);
            block.SetColor(EmissionColorId, c);
            r.SetPropertyBlock(block);
        }

        if (glowLight != null) glowLight.intensity = lightMaxIntensity * k;
    }
}
