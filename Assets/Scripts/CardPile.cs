using System;
using System.Collections.Generic;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class CardPile : MonoBehaviour
{
    //[SerializeField] private GameObject cardPrefab;
    [SerializeField] private GameObject _cardPrefab;
    [SerializeField] private CardsAmount cardsAmount;
    [SerializeField] private int numberOfCards;
    [SerializeField] private int2 randomNumberOfCards;
    [SerializeField] private float padding;
    [SerializeField] private bool previewGrid;
    private int cardsInPlay;
    public int CardsInPlay  { get => cardsInPlay;
        set => cardsInPlay = value; 
    }
    bool isRandom;
    private Vector2 gridSize;
    private Vector2 gridPosition;
    private CardsPool  cardsPool;
    private CardManager[] cardsInPileArray;
    private List<CardManager> cardsInPileList = new List<CardManager>();
    private CardManager card;
    private List<CardManager> faceUpCards = new List<CardManager>();

    private enum CardsAmount
    {
        random,
        number,
    }

    private void Awake()
    {
        isRandom = cardsAmount == CardsAmount.random;
        if (isRandom)
        {
            cardsInPlay = RandomAmount();
        }

        if (!isRandom)
        {
            cardsInPlay = numberOfCards;
        }
    }
    private int RandomAmount()
    {
        int amount = Random.Range(randomNumberOfCards.x, randomNumberOfCards.y);
        return amount;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    private void CreateGrid()
    {
        RectTransform cardRect;
        if (cardsPool != null)
            cardRect = cardsPool.cardPrefab.GetComponent<RectTransform>();
        else cardRect = _cardPrefab.GetComponent<RectTransform>();
        float cardWidth = cardRect.rect.width * Mathf.Abs(cardRect.localScale.x);
        float cardHeight = cardRect.rect.height * Mathf.Abs(cardRect.localScale.y);
        int columns = Mathf.FloorToInt(Mathf.Sqrt(cardsInPlay));
        int rows = Mathf.CeilToInt((float)cardsInPlay / columns);
        gridSize = new Vector2(columns * (cardWidth + padding), rows * (cardHeight + padding));
        gridPosition = gridSize / 2f;
    }
// PopulateGrid called from CardsPool
    public void PopulateGrid()
    {
        if (cardsInPlay <= 0) return;
        cardsPool = CardsPool.instance;
        CreateGrid();
        
        cardsInPileArray = GetComponentsInChildren<CardManager>(true);
        for (int i = 0; i < cardsInPileArray.Length; i++)
        {
            cardsInPileList.Add(cardsInPileArray[i]);
        }

        int side = Mathf.FloorToInt(Mathf.Sqrt(cardsInPlay));
        RectTransform prefabRect = cardsPool.cardPrefab.GetComponent<RectTransform>();
        float cardWidth = prefabRect.rect.width * Mathf.Abs(prefabRect.localScale.x);
        float cardHeight = prefabRect.rect.height * Mathf.Abs(prefabRect.localScale.y);

        for (int index = 0; index < cardsInPlay; index++)
        {
            int row = index / side;
            int column = index % side;
            //RectTransform card = Instantiate(cardPrefab, transform, false).GetComponent<RectTransform>();
            card = cardsInPileList[index];
                
            RectTransform cardRect = card.GetComponent<RectTransform>();

            cardRect.anchorMin = cardRect.anchorMax = new Vector2(0.5f, 0.5f);
            cardRect.sizeDelta = prefabRect.rect.size;
            cardRect.localRotation = Quaternion.identity;
            cardRect.localPosition = new Vector3(
                -gridPosition.x + (column + cardRect.pivot.x) * (cardWidth + padding),
                gridPosition.y - (row + 1f - cardRect.pivot.y) * (cardHeight + padding),
                0f);
        }
    }

    public List<CardManager> CheckFaceUpCards()
    {
        faceUpCards.Clear();
        for (int index = 0; index < cardsInPlay; index++)
        {
            card = cardsInPileList[index];
            Debug.Log("card pile: " + gameObject.name +" index: " + index);
            if (card.IsFaceUp)
            {
                faceUpCards.Add(card);
            }
        }
        Debug.Log("card pile: " + gameObject.name + "face up list: " + faceUpCards.Count);
        return faceUpCards;
    }

    public void RemoveCardFromPile(CardManager cardManager)
    {
        for (int i = 0; i < cardsInPileList.Count; i++)
        {
            if (cardsInPileList[i] == cardManager)
            {
                cardsInPileList.RemoveAt(i);
                Debug.Log("removed card pile: " + gameObject.name + " index: " + i + " card in pile count: " + cardsInPileList.Count);
            }
        }
    }

    void OnDrawGizmos()
    {
        if (!Application.isPlaying && previewGrid)
        {
            Awake();
            CreateGrid();
        }
        
        Gizmos.color = Color.red;
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.DrawWireCube(Vector3.zero, new Vector3(gridSize.x, gridSize.y, 0f));
        //Debug.Log("gridSize:" + gridSize);
    }
}
