using UnityEngine;
using DG.Tweening;

public class MatchSequence : MonoBehaviour
{
    private SelectionManeger selectionManeger;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        selectionManeger = GetComponentInParent<SelectionManeger>();
        selectionManeger.OnMatchFound += CallSeq;
    }

    private void CallSeq(object sender, SelectionManeger.OnMatchFoundArg arg)
    {
        Seq();
    }

    private void Seq()
    {
        Sequence  seq = DOTween.Sequence();
        //seq.Append()
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
