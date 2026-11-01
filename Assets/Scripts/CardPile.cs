using System;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class CardPile : MonoBehaviour
{
    [SerializeField] private GameObject cardPrefab;
    [SerializeField] private CardsAmount cardsAmount;
    [SerializeField] private int numberOfCards;
    [SerializeField] private int2 randomNumberOfCards;
    private int cardsInPlay;
    bool isRandom;
    private Vector2 gridSize;
    private Vector2 gridPosition;
    
    private enum CardsAmount
    {
        random,
        number,
    }

    private int RandomAmount()
    {
        int amount = Random.Range(randomNumberOfCards.x, randomNumberOfCards.y);
        return amount;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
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
        CreateGrid();
        PopulateGrid();
    }

    private void CreateGrid()
    {
        RectTransform cardRect = cardPrefab.GetComponent<RectTransform>();
        float cardWidth = cardRect.rect.width * Mathf.Abs(cardRect.localScale.x);
        float cardHeight = cardRect.rect.height * Mathf.Abs(cardRect.localScale.y);
        int columns = Mathf.FloorToInt(Mathf.Sqrt(cardsInPlay));
        int rows = Mathf.FloorToInt((float)cardsInPlay / columns);
        gridSize = new Vector2(columns * cardWidth, rows * cardHeight);
        gridPosition = gridSize / 2f;
    }

    private void PopulateGrid()
    {
        if (cardsInPlay <= 0) return;

        int side = Mathf.FloorToInt(Mathf.Sqrt(cardsInPlay));
        RectTransform prefabRect = cardPrefab.GetComponent<RectTransform>();
        float cardWidth = prefabRect.rect.width * Mathf.Abs(prefabRect.localScale.x);
        float cardHeight = prefabRect.rect.height * Mathf.Abs(prefabRect.localScale.y);

        for (int index = 0; index < cardsInPlay; index++)
        {
            int row = index / side;
            int column = index % side;
            RectTransform card = Instantiate(cardPrefab, transform, false)
                .GetComponent<RectTransform>();

            card.anchorMin = card.anchorMax = new Vector2(0.5f, 0.5f);
            card.sizeDelta = prefabRect.rect.size;
            card.localRotation = Quaternion.identity;
            card.localPosition = new Vector3(
                -gridPosition.x + (column + card.pivot.x) * cardWidth,
                gridPosition.y - (row + 1f - card.pivot.y) * cardHeight,
                0f);
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.DrawWireCube(Vector3.zero, new Vector3(gridSize.x, gridSize.y, 0f));
    }
}
