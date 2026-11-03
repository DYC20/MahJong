using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using Random = System.Random;

public class CardManager : MonoBehaviour
{
    [SerializeField] private List<Card_SO> availableCards = new List<Card_SO>();
    private Card_SO currentCard; 
    
    private Image cardImage;
    private Sprite backCardSprite;
    private Color backColor;
    [SerializeField] private bool isFaceUp;
    public bool IsFaceUp { get => isFaceUp;}
    private Camera MainCamera;
    private Canvas holderCanvas;
    private CanvasManager canvasManager;
    private List<Canvas> upperCanvasList = new List<Canvas>();
    
    [SerializeField] private ParticleSystem selectEffect;
    

    private void Awake()
    {
        MainCamera = Camera.main;
        canvasManager = CanvasManager.instance;
        holderCanvas = GetComponentInParent<Canvas>();
    }

    private void OnEnable()
    {
        int randomCardIndex = UnityEngine.Random.Range(0, availableCards.Count);
        currentCard = availableCards[randomCardIndex];
        backCardSprite = currentCard.GetBackSprite();
        backColor = currentCard.GetBackColor();
        AssignCard();
    }

    private void Start()
    {
        FlipCard();
    }

    private void AssignCard()
    {
        cardImage = gameObject.GetComponent<Image>();
        if (isFaceUp)
        {
            cardImage.sprite = currentCard.GetCardSprite();
            cardImage.color = Color.white;
        }

        if (!isFaceUp)
        {
            cardImage.sprite = backCardSprite;
            cardImage.color = backColor;
            Debug.Log("Back color: " + cardImage.color);
        }
    }

    private void FlipCard()
    {
        if (isFaceUp)
            return;
        if (!CheckIfCovered())
        {
            isFaceUp = true;
            AssignCard();
        }
    }

    private bool CheckIfCovered()
    {
        Rect lowerRect = new Rect();
        Rect upperRect = new Rect();
        CheckUpperCanvases();
        foreach (Canvas canvas in upperCanvasList)
        {
            lowerRect = GetCardRect(GetComponent<RectTransform>(), holderCanvas);
            upperRect = GetCardRect(canvas.GetComponent<RectTransform>(), canvas);
        }
        bool isCovered = lowerRect.Overlaps(upperRect);
        return isCovered;
    }

    private Rect GetCardRect(RectTransform card, Canvas canvas)
    {
        Vector3 [] cardCorners = new Vector3[4];
        card.GetWorldCorners(cardCorners);
        
        Vector2 min = new Vector2(float.PositiveInfinity, float.PositiveInfinity);
        Vector2 max = new Vector2(float.NegativeInfinity, float.NegativeInfinity);

        foreach (Vector3 corner in cardCorners)
        {
            Vector2 point = RectTransformUtility.WorldToScreenPoint(canvas.worldCamera, corner);
            min = Vector2.Min(min, point);
            max = Vector2.Max(max, point);
        }
        return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
    }

    private void CheckUpperCanvases()
    {
        foreach (Canvas canvas in canvasManager.GetCanvases)
        {
            if (canvas.sortingOrder > holderCanvas.sortingOrder)
                upperCanvasList.Add(canvas);
        }
    }

    public CardManager SelectCard()
    {
        RectTransform rect = GetComponent<RectTransform>();
        Vector3 pos = rect.TransformPoint(rect.rect.center);
        Instantiate(selectEffect, pos, Quaternion.identity);
        Debug.Log("Selected card");

        return this;
    }

    public (Card_SO.CardNumber, Card_SO.CardType) GetCardValues()
    {
        return (currentCard.GetCardNumber(),currentCard.GetCardType());
    }

    private void OnDrawGizmos()
    {
        Vector2 cardPosition = RectTransformUtility.WorldToScreenPoint(MainCamera, MainCamera.transform.position);
        Gizmos.color = Color.yellow;
        Gizmos.DrawSphere(cardPosition,1);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}