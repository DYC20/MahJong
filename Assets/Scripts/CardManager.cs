using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Random = System.Random;

public class CardManager : MonoBehaviour
{
    [SerializeField] private List<Card_SO> availableCards = new List<Card_SO>();
    [SerializeField] private GameObject OutlineImage_A;
    [SerializeField] private GameObject OutlineImage_B;
    [SerializeField] private ParticleSystem selectionPS_A;
    [SerializeField] private ParticleSystem selectionPS_B;
    private Card_SO currentCard;

    private MaterialTransition materialTransition;
    //private Material outlineMat;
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
    }

    private void OnEnable()
    {
        canvasManager = CanvasManager.instance;
        holderCanvas = GetComponentInParent<Canvas>();
        if (availableCards.Count == 0)
        {
            Debug.LogError("No available cards assigned.", this);
            return;
        }
        int randomCardIndex = UnityEngine.Random.Range(0, availableCards.Count);
        currentCard = availableCards[randomCardIndex];
        backCardSprite = currentCard.GetBackSprite();
        backColor = currentCard.GetBackColor();
        FlipCard();
    }

    private void OnDisable()
    {
        if (cardImage != null)
            cardImage.sprite = null;
    }

    private void Start()
    {

    }

    private void AssignCard()
    {
        cardImage = gameObject.GetComponent<Image>();
        if (isFaceUp)
        {
            cardImage.sprite = currentCard.GetCardSprite();
            cardImage.color = startColor;
        }

        if (!isFaceUp)
        {
            cardImage.sprite = backCardSprite;
            cardImage.color = backColor;
            //Debug.Log("Back color: " + cardImage.color);
        }
    }

    private void FlipCard()
    {
        isFaceUp = !CheckIfCovered();
        AssignCard();
    }

    private bool CheckIfCovered()
    {
        Rect lowerRect = GetCardRect(GetComponent<RectTransform>(), holderCanvas);
        CheckUpperCanvases();
        foreach (Canvas canvas in upperCanvasList)
        {
            Rect upperRect = GetCardRect(canvas.GetComponent<RectTransform>(), canvas);
            if (lowerRect.Overlaps(upperRect))
                return true;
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
    public (CardManager cardManager ,MaterialTransition materialTransition) SelectCard(bool isA, bool playFX)
    {
        if (playFX)
        {
            RectTransform rect = GetComponent<RectTransform>();
            Vector3 pos = rect.TransformPoint(rect.rect.center);
            if (isA)
                selectionPS_A.Play();
            if (!isA)
                selectionPS_B.Play();
        
            materialTransition = GetOutlineMaterial(isA);
            materialTransition.StartCoroutine(materialTransition.SelectMaterial());
            Debug.Log("Selected card");
        }
        return (this, materialTransition);
    }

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

    public void UnselectCard()
    {
        Debug.Log("Unselect card: " + gameObject.name);
        materialTransition.StartCoroutine(materialTransition.UnselectMaterial());
        materialTransition.IsSelected =  false;
    }
//called from InputManager
    public void Match(bool isA)
    {
        if (isA)
            selectionPS_A.Play();
        if (!isA)
            selectionPS_B.Play();
        Color cardColor = cardImage.color;
        cardColor.a = 0;
        cardImage.color = cardColor;
    }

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
