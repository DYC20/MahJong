using System.Collections.Generic;
using UnityEngine;

public class ReShuffleCards : MonoBehaviour
{
    private CanvasManager canvasManager;
    //private List<Canvas> activeCanvase = new List<Canvas>();
    List<CardManager> faceUpCards =  new List<CardManager>();
    private void Awake()
    {
        canvasManager = CanvasManager.instance;
        if(canvasManager == null)
            Debug.LogError("ReShuffleCards canvas manager not found");
    }

    private void Start()
    {
        
    }
//called from Re-Shuffle BTN
    public void Reshuffle()
    {
        CardManager card = new CardManager();
        List<Canvas> activeCanvas = canvasManager.GetCanvases;
        for (int i = 0; i < canvasManager.GetCanvases.Count; i++)
        {
            Debug.LogWarning("canvas found: " + canvasManager.GetCanvases[i].gameObject.name);
            
            CardPile currentCardPile =  activeCanvas[i].GetComponentInChildren<CardPile>();
            List<CardManager> localFaceUpCards = currentCardPile.CheckFaceUpCards();
            
            Debug.LogWarning("CardPile found: " + currentCardPile.gameObject.name);   
            Debug.LogWarning("count cards pileList" + localFaceUpCards.Count);
            
            for (int j = 0; j < localFaceUpCards.Count; j++)
            {
                card = localFaceUpCards[j].gameObject.GetComponent<CardManager>();
                faceUpCards.Add(card);
                Debug.Log("face up count on add to list: " + faceUpCards.Count);
            }
        }
        for (int i = 0; i < faceUpCards.Count; i++)
        {
            faceUpCards[i].ReAssignCard();
        }
        Debug.Log("face up count on reshuffle: " + faceUpCards.Count);
        faceUpCards.Clear();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
}
