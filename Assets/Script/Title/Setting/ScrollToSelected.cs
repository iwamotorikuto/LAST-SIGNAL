using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ScrollToSelected : MonoBehaviour
{
    [SerializeField] ScrollRect scrollRect;
    [SerializeField] float margin = 20.0f;  //項目と端の余白
    [SerializeField] float speed = 12.0f;   //スクロールの速さ

    private GameObject lastSelected;
    private Vector2 goalPosition;
    private bool isScrolling = false;

    private void OnEnable()
    {
        lastSelected = null;
        isScrolling = false;
    }

    void Update()
    {
        if(EventSystem.current == null)
        {
            return;
        }

        //選択している項目が変わった時だけ、目的の位置を計算する
        GameObject selected = EventSystem.current.currentSelectedGameObject;
        if (selected != null && selected != lastSelected)
        {
            lastSelected = selected;
            CalculateGoal(selected);
        }

        if(!isScrolling)
        {
            return;
        }

        //ポーズでも動くようにunscaledの時間を使って、目的の位置へと寄せる
        RectTransform content = scrollRect.content;
        content.anchoredPosition = Vector2.Lerp(content.anchoredPosition, goalPosition, Time.unscaledDeltaTime * speed);

        if((content.anchoredPosition - goalPosition).sqrMagnitude < 0.01f)
        {
            content.anchoredPosition = goalPosition;
            isScrolling = false;
        }
    }

    //選んだ範囲が見える範囲からはみ出している場合は、どれだけ動かすかを計算する
    private void CalculateGoal(GameObject selected)
    {
        RectTransform target = selected.GetComponent<RectTransform>();
        RectTransform content = scrollRect.content;
        RectTransform viewport = scrollRect.viewport != null ? scrollRect.viewport : scrollRect.GetComponent<RectTransform>();

        //このスクロールの中の項目が無ければ、何もしない
        if (target == null || !target.IsChildOf(content))
        {
            isScrolling = false;
            return;
        }

        //項目の位置を見える範囲から見た座標で調べる
        Bounds bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(viewport, target);

        float diff = 0.0f;
        if (bounds.max.y + margin > viewport.rect.yMax)
        {
            diff = bounds.max.y + margin - viewport.rect.yMax;  //上にはみ出している場合
        }
        else if (bounds.min.y - margin < viewport.rect.yMin)
        {
            diff = bounds.min.y - margin - viewport.rect.yMin;  //下にはみ出している場合
        }

        goalPosition = content.anchoredPosition - new Vector2(0, diff);
        isScrolling = diff != 0.0f;
    }

}
