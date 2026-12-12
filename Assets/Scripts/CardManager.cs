using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Random = System.Random;

public class CardManager : MonoBehaviour
{
    private SelectionManeger selectionManeger;
    private List<Card_SO> availableCards = new List<Card_SO>();
    public List<Card_SO> AvailableCards
    {
        get => availableCards;
        set => availableCards = value;
    }

    [SerializeField] private ParticleSystem selectionPS;
    private Card_SO currentCard;
    private GetOutlineColor getOutlineColor;
    Color materialColor = new Color();
    private MaterialTransition materialTransition;
    private RectTransform rect;
    private Image cardImage;
    private Sprite backCardSprite;
    private Color backColor;
    [SerializeField] private bool isFaceUp;
    public bool IsFaceUp { get => isFaceUp;}
    private Camera MainCamera;
    private Canvas holderCanvas;
    private CanvasManager canvasManager;
    private List<Canvas> upperCanvasList = new List<Canvas>();
    private Color startColor;
    private SelectionPSManager selectionPSManager;
    private bool removed = false;
    public bool IsRemoved { get => removed;}


    private void Awake()
    {
        cardImage = GetComponent<Image>();
        MainCamera = Camera.main;
        canvasManager = CanvasManager.instance;
        holderCanvas = GetComponentInParent<Canvas>();
        materialTransition = GetComponentInChildren<MaterialTransition>();
        startColor = cardImage.color;
        gameObject.SetActive(false);
        rect = GetComponent<RectTransform>();
    }

    private void OnEnable()
    {
        canvasManager = CanvasManager.instance;
        holderCanvas = GetComponentInParent<Canvas>();
        
        Color cardColor = cardImage.color;
        cardColor.a = 1;
        cardImage.color = cardColor;
        rect.localScale = Vector3.one;
        
        if (availableCards.Count == 0)
        {
         //   Debug.LogError("No available cards assigned.", this);
            return;
        }

        FlipCard();
    }

    private void OnDisable()
    {
        Color cardColor = cardImage.color;
        cardColor.a = 0;
        cardImage.color = cardColor;
        
        rect.localScale = Vector3.zero;
    }

    private void Start()
    {
        selectionManeger = SelectionManeger.instance;
        //selectionManeger.OnMatchFound += Match;
        getOutlineColor = GetComponentInChildren<GetOutlineColor>();
        Debug.Log("removed: " + removed);
    }
// Called from Taki_Powerup
    public void AssignCard(Card_SO cardSO)
    {
        Debug.Log("Assign card: " + gameObject.name);
        currentCard = cardSO;
        backCardSprite = currentCard.GetBackSprite();
        backColor = currentCard.GetBackColor();
        
        cardImage = gameObject.GetComponent<Image>();
        
        if (isFaceUp)
        {
            cardImage.sprite = currentCard.GetCardSprite();
            cardImage.color = startColor;
            Debug.Log("isFaceUp: " + gameObject.name);
        }

        if (!isFaceUp)
        {
            cardImage.sprite = backCardSprite;
            cardImage.color = backColor;
            //Debug.Log("Back color: " + cardImage.color);
        }
    }
//Called from ReShuffleCard
    public void ReAssignCard()
    {
        int randomCardIndex = UnityEngine.Random.Range(0, availableCards.Count);
        AssignCard(availableCards[randomCardIndex]);
        Debug.Log("Re-Assign card: " + gameObject.name);
    }

    private void FlipCard()
    {
        isFaceUp = CheckIfCovered();
        Debug.Log("is face up on flip: " + isFaceUp);
        int randomCardIndex = UnityEngine.Random.Range(0, availableCards.Count);
        AssignCard(availableCards[randomCardIndex]);
    }

    private bool CheckIfCovered()
    {
        Rect lowerRect = GetCardRect(GetComponent<RectTransform>(), holderCanvas);
        List<CardManager> upperCanvasesCards = new List<CardManager>();
        CheckUpperCanvases();
        foreach (Canvas canvas in upperCanvasList)
        {
            CardManager[] tempCard = canvas.GetComponentsInChildren<CardManager>(true);
            foreach (CardManager card in tempCard)
                upperCanvasesCards.Add(card);
            
        }
        for (int i = 0; upperCanvasesCards.Count > i; i++)
        {
            //           Debug.Log("uppercanvas GO instenceID: " + upperCanvasesCards[i].gameObject.GetInstanceID());
            Rect upperRect = GetCardRect(upperCanvasesCards[i].GetComponent<RectTransform>(), 
                upperCanvasesCards[i].GetComponentInParent<Canvas>());
           // Debug.Log("upper card rect: " + upperRect);
            if (lowerRect.Overlaps(upperRect))
            {
                if (upperCanvasesCards[i].gameObject.GetComponent<CardManager>().IsRemoved)
                    return true;
              // Debug.LogWarning("uppercanvas GO instenceID: " + upperCanvasesCards[i].gameObject.GetInstanceID());
                    return false;
            }

        }
        return true;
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
        upperCanvasList.Clear();
        foreach (Canvas canvas in canvasManager.GetCanvases)
        {
            if (canvas.sortingOrder > holderCanvas.sortingOrder)
                upperCanvasList.Add(canvas);
        }
    }
//called form SelectionManager
    public void SelectCard(int selectionIndex)
    {
        RectTransform rect = GetComponent<RectTransform>();
        Vector3 pos = rect.TransformPoint(rect.rect.center);
        
        materialColor = getOutlineColor.GetSelectedColor(selectionIndex);
        selectionPSManager = selectionPS.GetComponent<SelectionPSManager>();
        selectionPSManager.AsignColor(materialColor);
        selectionPSManager.PlayFX();

        materialTransition.StartCoroutine(materialTransition.SelectMaterial(selectionIndex));
        Debug.Log("Selected card");
    }

    public void UnselectCard()
    {
        Debug.Log("Unselect card: " + gameObject.name);
        materialTransition.StartCoroutine(materialTransition.UnselectMaterial());
        materialTransition.IsSelected =  false;
    }
//calleeed from MatchSequence
    public void MatchCard()
    {
        CardPile cardPile = GetComponentInParent<CardPile>();
        if (cardPile == null)
        {
            Debug.Log("CardPile is null");
        }
        cardPile.RemoveCardFromPile(gameObject.GetComponent<CardManager>());
        selectionPSManager.PlayFX();

        removed = true;
        //OnDisable();
    }
    /*private void Match(object sender, SelectionManeger.OnMatchFoundArg arg)
    {
        bool isMatch = false;
        for (int i = 0; i < arg.matchedCards.Count; i++)
        {
            CardManager currentCard = arg.matchedCards[i];
            int currentCardID = currentCard.GetInstanceID();
            if (currentCardID == this.GetInstanceID())
            {
                isMatch = true;
                Debug.Log("Matched card index: " + i);
                break;
            }
            else
            {
                isMatch = false;
                Debug.Log("Unmatched card index: " + i);
            }
        }
        if (isMatch)
        {
            selectionPSManager.PlayFX();
            OnDisable();
        }
        else
        {
            Debug.Log("Unmatched card");
        }

        FlipLowerCanvasCards();
    }*/
    

    //called from MatchSequence
    public void FlipLowerCanvasCards()
    {
        Debug.Log("FlipLowerCanvasCards");
        List<CardManager> cardsToFlip = new List<CardManager>();
        List<Canvas> lowerCanvas = new List<Canvas>();
        foreach (Canvas canvas in canvasManager.GetCanvases)
        {
            
            if (canvas.sortingOrder < holderCanvas.sortingOrder)
            {
                lowerCanvas.Add(canvas);
                Debug.Log("Canvas Added: " + canvas.name);
            }
        }
        for (int i = 0; i < lowerCanvas.Count; i++)
        {
            CardManager[] cards = lowerCanvas[i].GetComponentsInChildren<CardManager>(true);
            foreach (CardManager card in cards)
                if (!card.IsFaceUp)
                    cardsToFlip.Add(card);
        }

        for (int i = 0; i < cardsToFlip.Count; i++)
        {
            cardsToFlip[i].FlipCard();
            Debug.Log("Flipped card in list: " + i);
        }
        StartCoroutine(RemoveCard());
    }

    public (Card_SO.CardNumber, Card_SO.CardType) GetCardValues()
    {
        return (currentCard.GetCardNumber(),currentCard.GetCardType());
    }

    private IEnumerator RemoveCard()
    {
        ParticleSystem selectionPS = GetComponentInChildren<SelectionPSManager>().SelectionPS;
        Debug.Log("selectionPS isnt null");
        if (selectionPS == null)
            Debug.Log("No selection ps!");
        yield return new WaitUntil(() => !selectionPS.IsAlive());
        CardPile cardPile = GetComponentInParent<CardPile>();
        cardPile.CardsInPlay--;
        Debug.Log("Removed card: " + cardPile.CardsInPlay);
        Destroy(gameObject);
    }

    private void OnDrawGizmos()
    {
        if (MainCamera == null)
            return;
        Vector2 cardPosition = RectTransformUtility.WorldToScreenPoint(MainCamera, MainCamera.transform.position);
        Gizmos.color = Color.yellow;
        Gizmos.DrawSphere(cardPosition,1);  
    }

    // Update is called once per frame
    void Update()
    {

    }
}
