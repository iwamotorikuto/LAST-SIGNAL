using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPCMiniMap : MonoBehaviour
{
    [Header("波紋")]
    [SerializeField] private Color rippleColor = new Color(0.2f, 1.0f, 0.3f, 1.0f);
    [SerializeField] private int rippleCount = 2;    //波紋の数
    [SerializeField] private float duration = 1.0f;  //波紋が広がるまでの時間(秒)
    [SerializeField] private float minSize = 1.0f;   //波紋の最小の大きさ
    [SerializeField] private float maxSize = 12.0f;  //波紋の最大の大きさ
    [SerializeField] private float interval = 1.0f;  //波紋が出る間隔

    [Header("中心の点")]
    [SerializeField] private float dotSize = 2.0f;   //中心の点の大きさ

    [Header("残り時間が少ないとき")]
    [SerializeField] private float fadeStartTime = 5.0f; //この時間から段々薄くなる

    private NPCLifeTime life;
    private SpriteRenderer[] ripples;  //波紋の輪
    private SpriteRenderer dot;       //中心の点
    private float animTime;           //波紋の時間

    private static Sprite ringSprite;
    private static Sprite dotSprite;

    void Start()
    {
        life = GetComponentInParent<NPCLifeTime>();

        if(ringSprite == null)
        {
            ringSprite = CreateSprite(true);
        }

        if(dotSprite == null)
        {
            dotSprite = CreateSprite(false);
        }

        //波紋の輪を作る
        ripples = new SpriteRenderer[rippleCount];
        for(int i = 0; i < rippleCount; i++)
        {
            ripples[i] = CreateRenderer("Ripple" + i, ringSprite, 10);
        }

        //中心の点を作る
        dot = CreateRenderer("Dot", dotSprite, 11);
        dot.transform.localScale = Vector3.one * dotSize;
        dot.color = rippleColor;
    }

    void Update()
    {
        if(life == null)
        {
            return;
        }

        //助けた後には波紋も点も消す
        if(life.IsRescued)
        {
            SetVisible(false);
            return;
        }

        SetVisible(true);

        animTime += Time.deltaTime;

        //残り時間が少なくなると薄くなる
        float fade = 1.0f;
        if(life.RemainingTime <= fadeStartTime)
        {
            fade = Mathf.Clamp01(life.RemainingTime / fadeStartTime);
        }

        for(int i = 0; i < rippleCount; i++)
        {
            //広がる時間と波紋の数を考慮した1周分の長さ
            float cycle = duration + interval;

            //波紋ごとに開始をずらすようにして、一定間隔で流れるようにする
            float time = (animTime + cycle * i / rippleCount) % cycle;

            Color c = rippleColor;

            if (time > duration)
            {
                c.a = 0.0f;
                ripples[i].color = c;
                continue;
            }

            float t = time / duration;

            //広がりながら透明になる
            float size = Mathf.Lerp(minSize, maxSize, t);
            ripples[i].transform.localScale = Vector3.one * size;

            c.a = (1.0f - t) * rippleColor.a * fade;
            ripples[i].color = c;
        }

        //中心の点も同じように薄くなる
        Color dotColor = rippleColor;
        dotColor.a = rippleColor.a * fade;
        dot.color = dotColor;
     }

    //波紋の画像を表示
    private SpriteRenderer CreateRenderer(string objName, Sprite sprite, int order)
    {
        GameObject obj = new GameObject(objName);
        obj.layer = gameObject.layer;
        obj.transform.SetParent(transform, false);
        obj.transform.localRotation = Quaternion.Euler(90.0f, 0.0f, 0.0f);

        SpriteRenderer spriteRender = obj.AddComponent<SpriteRenderer>();
        spriteRender.sprite = sprite;
        spriteRender.sortingOrder = order;
        return spriteRender;
    }

    private void SetVisible(bool visible)
    {
        foreach(SpriteRenderer spriteRenderer in ripples)
        {
            spriteRenderer.enabled = visible;
        }
        dot.enabled = visible;
    }

    //白い円
    private static Sprite CreateSprite(bool ring)
    {
        int size = 128;
        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        texture.wrapMode = TextureWrapMode.Clamp;

        float center = (size - 1) * 0.5f;
        float radius = size * 0.5f;

        for(int y = 0; y < size; y++)
        {
            for(int x = 0; x < size; x++)
            {
                //中心からの距離(0～1)
                float dist = Vector2.Distance(new Vector2(x, y), new Vector2(center, center)) / radius;
                float alpha;
                if(ring)
                {
                    //輪:中心から0.85の付近だけ濃くなり、内側と外側は滑らかに消える
                    alpha = Mathf.Clamp01(1.0f - Mathf.Abs(dist - 0.85f) / 0.12f);
                }
                else
                {
                    //点:円の端だけを滑らかにする
                    alpha = Mathf.Clamp01((1.0f - dist) / 0.1f);
                }

                texture.SetPixel(x, y, new Color(1.0f, 1.0f, 1.0f, alpha));
            }
        }
        texture.Apply();

        return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }

}
