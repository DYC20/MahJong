using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Random = System.Random;

public class CardManager : MonoBehaviour
{
    private SelectionManeger selectionManeger;
    [SerializeField] private List<Card_SO> availableCards = new List<Card_SO>();
    //[SerializeField] private GameObject OutlineImage;
    [SerializeField] private ParticleSystem selectionPS;
    private Card_SO currentCard;
    private GetOutlineColor getOutlineColor;
    Color materialColor = new Color();
    private MaterialTransition materialTransition;
    //private Material outlineMat;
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


    private void Awake()
    {
        cardImage = GetComponent<Image>();
        MainCamera = Camera.main;
        canvasManager = CanvasManager.instance;
        holderCanvas = GetComponentInParent<Canvas>();
        //outlineMat = OutlineImage.GetComponent<Renderer>().material;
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

        FlipCard(this, null);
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
        selectionManeger.OnMatchFound += Match;
        selectionManeger.OnMatchFound += FlipCard;
        getOutlineColor = GetComponentInChildren<GetOutlineColor>();
    }

    private void AssignCard()
    {
        int randomCardIndex = UnityEngine.Random.Range(0, availableCards.Count);
        currentCard = availableCards[randomCardIndex];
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
        AssignCard();
        Debug.Log("Re-Assign card: " + gameObject.name);
    }

    private void FlipCard(object sender, SelectionManeger.OnMatchFoundArg arg)
    {
        isFaceUp = !CheckIfCovered();
        //Debug.Log("is face up on flip: " + isFaceUp);
        AssignCard();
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
//            Debug.Log("uppercanvas GO instenceID: " + upperCanvasesCards[i].gameObject.GetInstanceID());
            Rect upperRect = GetCardRect(upperCanvasesCards[i].GetComponent<RectTransform>(), 
                upperCanvasesCards[i].GetComponentInParent<Canvas>());
            if (lowerRect.Overlaps(upperRect))
            {
  //              Debug.LogWarning("uppercanvas GO instenceID: " + upperCanvasesCards[i].gameObject.GetInstanceID());
                 return true;
            }
               
        }
        return false;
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
//called form InputManager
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
/*
    private MaterialTransition GetOutlineMaterial(bool isA)
    {
        if (isA)
        {
            return OutlineImage_A.gameObject.GetComponent<MaterialTransition>();
        }
        else
        {
            return OutlineImage_B.gameObject.GetComponent<MaterialTransition>();
        }
    }
*/
    public void UnselectCard()
    {
        Debug.Log("Unselect card: " + gameObject.name);
        materialTransition.StartCoroutine(materialTransition.UnselectMaterial());
        materialTransition.IsSelected =  false;
    }
//called from InputManager
    private void Match(object sender, SelectionManeger.OnMatchFoundArg arg)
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
    }
    

    /*
    private void FlipLowerCanvasCards()
    {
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
                cardsToFlip.Add(card);
        }

        for (int i = 0; i < cardsToFlip.Count; i++)
        {
            cardsToFlip[i].FlipCard();
            Debug.Log("Flipped card in list: " + i);
        }
    }
*/
    public (Card_SO.CardNumber, Card_SO.CardType) GetCardValues()
    {
        return (currentCard.GetCardNumber(),currentCard.GetCardType());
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
