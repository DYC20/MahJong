using System;
using System.Collections.Generic;
using UnityEngine;

public class SelectionManeger : MonoBehaviour
{
    public  static SelectionManeger instance;
    private List<CardManager> selectedCards;
    public List<CardManager> SelectedCards { get => selectedCards; set => selectedCards = value; }
    private bool first;
    public event EventHandler<OnMatchFoundArg> OnMatchFound;

    public class OnMatchFoundArg : EventArgs
    {/*
        private int matchIndex = 0;
        public int MatchIndex
        {
            get => IncrementMatchIndex();
        }*/
        public int cardsMatchedAmount;
        public List<CardManager> matchedCards;
        public Card_SO.CardNumber cardNumber;
        public Card_SO.CardType  cardType;
      //  int matchNumber = 0;
/*
        private int IncrementMatchIndex()
        {
            matchIndex ++;
            Debug.LogWarning("MatchIndex: " + matchIndex);
            return matchIndex;
        }*/
    }

    private void Awake()
    {
        instance = this;
    }

    public void PerformSelection()
    {
        int count = selectedCards.Count;
        Debug.Log("PerformSelection() selectionCards: " + selectedCards.Count);
        int lastIndex = count -1;
        
        if (count <= 1)
        {
            first = true;
        }
        else
            first = false;

        if (!first)
        {
            int lastID = selectedCards[lastIndex].gameObject.GetInstanceID();
            for (int i = 0; i < lastIndex; i++)
            {
                int currentID =  selectedCards[i].gameObject.GetInstanceID();
                if (currentID == lastID)
                {
                    selectedCards[lastIndex].UnselectCard();
                    selectedCards.RemoveAt(lastIndex);
                    selectedCards.RemoveAt(i);
                    Debug.Log("PerformSelection() lastID: " + lastID);
                    Debug.Log("PerformSelection() currentID: " + currentID);
                    return;
                }
            }
        }

        Debug.Log("PerformSelection() lastIndex: "  + lastIndex);
        selectedCards[lastIndex].SelectCard(lastIndex);
    }

    public void CheckValues()
    {
        if (selectedCards.Count < 2)
            return;
        (Card_SO.CardNumber, Card_SO.CardType) firstCardValues = selectedCards[0].GetCardValues();
        
        for (int i = 0; i < selectedCards.Count; i++)
        {
            (Card_SO.CardNumber, Card_SO.CardType) currentCardValues = selectedCards[i].GetCardValues();
            if (firstCardValues.Equals(currentCardValues))
                continue;
            if (!firstCardValues.Equals(currentCardValues))
            {
                for (int j = 0; j < selectedCards.Count; j++)
                {
                    selectedCards[j].UnselectCard();
                }
                selectedCards.Clear();
                return;
            }
        }
        {
            int amount =  selectedCards.Count;
            Card_SO.CardNumber cardNumber = selectedCards[0].GetCardValues().Item1;
            Card_SO.CardType cardType = selectedCards[0].GetCardValues().Item2;
            OnMatchFound?.Invoke(this, new OnMatchFoundArg
            {
                cardsMatchedAmount = amount,  matchedCards = selectedCards, cardNumber = cardNumber,  cardType = cardType
            });
            for (int j = 0; j < selectedCards.Count; j++)
            {
                selectedCards[j].UnselectCard();
            }
            selectedCards.Clear();
            Debug.LogWarning("MATCH");
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        selectedCards = new List<CardManager>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
