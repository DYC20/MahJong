using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class MatchSequence : MonoBehaviour
{
    private SelectionManeger selectionManeger;
    private List<CardManager> matchedCards;
    [Header("Animation Settings")]
    [SerializeField] private float duration;
    [SerializeField] private Vector2 endPosition;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        selectionManeger = GetComponentInParent<SelectionManeger>();
        selectionManeger.OnMatchFound += CallSeq;
    }

    private void CallSeq(object sender, SelectionManeger.OnMatchFoundArg arg)
    {
        matchedCards = arg.matchedCards;
        Seq(matchedCards);
    }

    private void Seq(List<CardManager> cards)
    {
        Sequence  seq = DOTween.Sequence();
        List<CardManager> _cards = new List<CardManager>();
        for (int i = 0; i <= cards.Count - 1; i++)
        {
            RectTransform cardRect = cards[i].gameObject.GetComponent<RectTransform>();
            _cards.Add(cards[i]);
            seq.Append(cardRect.DOAnchorPos(cardRect.anchoredPosition + endPosition, duration))
                .Join(cardRect.DOScale(Vector3.zero, duration * 2))
                .AppendCallback(cards[i].MatchCard)
                .AppendCallback(cards[i].FlipLowerCanvasCards);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
