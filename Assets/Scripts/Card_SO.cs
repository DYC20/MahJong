using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "Card", menuName = "Card")]
public class Card_SO : ScriptableObject
{
    [SerializeField] private CardType cardType;
    [SerializeField] private CardNumber cardNumber;
    [SerializeField] private Sprite cardSprite;
    [SerializeField] private Sprite cardBack;
    [SerializeField] private Color backColor = Color.white;

    public enum CardType
    {
        Clover,
        Diamond,
        Heart,
        Spade,
        Taki,
        N_A
    }

    public enum CardNumber
    {
        A,
        two,
        three,
        four,
        five,
        six,
        seven,
        eight,
        nine,
        ten,
        J,
        Q,
        K,
        T,
        N_A
    }
/*
    public CardType GetRandomCardType()
    {
        CardType[] types = (CardType[])Enum.GetValues(typeof(CardType));
        return types[UnityEngine.Random.Range(0, types.Length)];
    }

    public CardNumber GetRandomCardNumber()
    {
        CardNumber[] numbers = (CardNumber[])Enum.GetValues(typeof(CardNumber));
        return numbers[UnityEngine.Random.Range(0, numbers.Length)];
    }
*/
    public Color GetBackColor()
    {
        return backColor;
    }
    public Sprite GetBackSprite()
    {
        return cardBack;
    }
    public Sprite GetCardSprite()
    {
        return cardSprite;
    }

    public CardNumber GetCardNumber()
    {
        return cardNumber;
    }

    public CardType GetCardType()
    {
        return cardType;
    }
}
