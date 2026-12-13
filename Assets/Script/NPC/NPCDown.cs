using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPCDown : MonoBehaviour
{
    static readonly int IsDownHash = Animator.StringToHash("IsDown");

    [SerializeField] Animator animator;
    public bool IsDown { get; private set; } = true; //最初からダウン

    void Awake()
    {
        if(animator == null) animator = GetComponent<Animator>();
        animator.SetBool(IsDownHash, IsDown);
    }

    //非表示から表示に戻るとアニメーターが初期化されて状態を入れ直す
    void OnEnable()
    {
        StartCoroutine(ApplyState());
    }

    private IEnumerator ApplyState()
    {
        animator.SetBool(IsDownHash, IsDown); //表示された瞬間に入れ直す
        yield return null;
        animator.SetBool(IsDownHash, IsDown); //1フレーム後に入れ直す(Animatorの初期化が終わるまで待つ)
    }

    public void Revive()
    {
        if (!IsDown) return;
        IsDown = false;
        animator.SetBool(IsDownHash, false);
    }
}
