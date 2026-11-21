using System.Collections.Generic;
using UnityEngine;

public class CardsPool : MonoBehaviour
{
    public static CardsPool instance;
    [SerializeField] public GameObject cardPrefab;
    private int poolSize;
    private CanvasManager  canvasManager;
    private List<Canvas> canvases = new List<Canvas>();
    private List<GameObject> cardsInPool =  new List<GameObject>();

    void Awake()
    {
        SingletonCheck();
    }
    private void SingletonCheck()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }
    private void OnDisable()
    {
        Debug.LogWarning(
            $"CardsPool disabled: enabled={enabled}, " +
            $"activeInHierarchy={gameObject.activeInHierarchy}",
            this);
    }
    void Start()
    {
        canvasManager = CanvasManager.instance;
        canvases = canvasManager.GetCanvases;

        DetermainPoolSize();
        InstantiateCards();
        AssignCardsParent();
    }

    private void AssignCardsParent()
    {
        int nextCard = 0;
        for (int i = 0; i < canvases.Count; i++)
        {
            CardPile cardPile = canvases[i].GetComponentInChildren<CardPile>();
            int requestedCards = cardPile.CardsInPlay;
            for (int c = 0; c < requestedCards; c++)
            {
                GameObject card = cardsInPool[nextCard++];
                card.transform.SetParent(cardPile.transform, false);
                card.transform.localScale = Vector3.one;
            }
            cardPile.PopulateGrid();
        }
        foreach (GameObject card in cardsInPool)
            card.SetActive(true);
    }

    private void InstantiateCards()
    {
        for (int i = 0; i < poolSize; i++)
        {
            GameObject card = Instantiate(cardPrefab, transform);
            cardsInPool.Add(card);
        }
    }

    private void DetermainPoolSize()
    {
        poolSize = 0;
        foreach (Canvas canvas in canvases)
        {
            int cardsInCanvas = canvas.GetComponentInChildren<CardPile>().CardsInPlay;
            poolSize += cardsInCanvas;
        }
    }

    void Update()
    {

    }
}
