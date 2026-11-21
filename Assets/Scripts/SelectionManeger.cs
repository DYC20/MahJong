using System;
using System.Collections.Generic;
using UnityEngine;

public class SelectionManeger : MonoBehaviour
{
    public  static SelectionManeger instance;
    private List<int> availableIndex = new List<int>();
    private readonly Dictionary<CardManager, int> selectionIndices = new Dictionary<CardManager, int>();
    private int nextSelectionIndex;
    private List<CardManager> selectedCards;
    public List<CardManager> SelectedCards { get => selectedCards; set => selectedCards = value; }
    private bool first;
    public event EventHandler<OnMatchFoundArg> OnMatchFound;

    public class OnMatchFoundArg : EventArgs
    {
        public int cardsMatchedAmount;
        public List<CardManager> matchedCards;
        public Card_SO.CardNumber cardNumber;
        public Card_SO.CardType  cardType;
    }

    private void Awake()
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

    public void PerformSelection()
    {
        int count = selectedCards.Count;
        Debug.Log("PerformSelection() selectionCards: " + selectedCards.Count);
        int lastIndex = count -1;
        CardManager card =  selectedCards[lastIndex];

        if (selectionIndices.TryGetValue(card, out int preIndex))
        {
            selectedCards.RemoveAt(lastIndex);
            selectedCards.Remove(card);
            selectionIndices.Remove(card);
            
            availableIndex.Add(preIndex);
            availableIndex.Sort();
            
            card.UnselectCard();
            return;
        }

        int selectionIndex;
        if (availableIndex.Count > 0)
        {
            selectionIndex = availableIndex[0];
            availableIndex.RemoveAt(0);
        }

        else
        {
            selectionIndex = nextSelectionIndex++;
        }
        
        selectionIndices.Add(card, selectionIndex);
        card.SelectCard(selectionIndex);
        /*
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
                    lastIndex --;
                    Debug.Log("Unselect lastID: " + lastID);
                    Debug.Log("unselect currentID: " + currentID);
                    Debug.Log("Unselect lastIndex: "  + lastIndex);
                    Debug.Log("selected cards count: " + selectedCards.Count);
                    return;
                }
            }
        }
        Debug.Log("PerformSelection() lastIndex: "  + lastIndex);
        selectedCards[lastIndex].SelectCard(lastIndex);
        */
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
                selectionIndices.Clear();
                availableIndex.Clear();
                nextSelectionIndex = 0;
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
            selectionIndices.Clear();
            availableIndex.Clear();
            nextSelectionIndex = 0;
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
