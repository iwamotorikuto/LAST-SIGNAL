using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum SEType
{
    None,
    GunShot, // 弾が発射されたときのSE
    PlayerWalk, // プレイヤーが歩いたときのSE
    PlayerJumpEnd, // プレイヤーが着地したときのSE
    PlayerDash, // プレイヤーがダッシュしたときのSE
    PlayerSquat, // プレイヤーがしゃがんだときのSE
    Reload, // レジスターしたときのSE
    BulletSwap, // 弾の交換時のSE
    Aiming, // エイム時のSE
    KnifeAttack // ナイフ攻撃時のSE
}

public class SEManager : MonoBehaviour
{
    public static SEManager Instance;

    [System.Serializable]
    public class SEData
    {
        public SEType type;
        public AudioClip clip;
    }

    [SerializeField] private AudioSource audioSource;
    [SerializeField] private List<SEData> seList;
    [SerializeField] private float stopDelay = 0.1f; // SEを止めるまでの遅延時間
    public bool IsSEPaused { get; set; }
    private Dictionary<SEType, AudioClip> seDictionary;

    private void Awake()
    {
        Instance = this;

        seDictionary = new Dictionary<SEType, AudioClip>();

        foreach (SEData se in seList)
        {
            seDictionary[se.type] = se.clip;
        }
    }

    private void Start()
    {
        
    }
    public void PlaySE(SEType type, float stopTime)
    {
        if (IsSEPaused)
            return;

        if (seDictionary.TryGetValue(type, out AudioClip clip))
        {
            audioSource.PlayOneShot(clip);
            StartCoroutine(StopAfterTime(stopTime));
        }
    }

    private IEnumerator StopAfterTime(float time)
    {
        yield return new WaitForSeconds(time);
        audioSource.Stop();
    }

    
}