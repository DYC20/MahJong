using System;
using System.Collections.Generic;
using UnityEngine;

public class CanvasManager : MonoBehaviour
{
    public static CanvasManager instance;
    [SerializeField] private List<Canvas> canvasesList = new List<Canvas>();
    public List<Canvas> GetCanvases { get { return canvasesList; } }
    private void Awake()
    {
        SingletonCheck();
        FindCanvasesInScene();
    }

    private void FindCanvasesInScene()
    {
        CardPile[] pileArray = FindObjectsByType<CardPile>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        for (int i = 0; i < pileArray.Length; i++)
        {
         Canvas currentCanvas = pileArray[i].GetComponentInParent<Canvas>(); 
         canvasesList.Add(currentCanvas);
        }
    }

    public List<CardManager> AllFaceUpCards()
    {
        List<CardManager> faceUpCards = new List<CardManager>();
        for (int i = 0; i < canvasesList.Count; i++)
        {
            List<CardManager> currentList;
            currentList = canvasesList[i].GetComponentInChildren<CardPile>().CheckFaceUpCards();
            for (int j = 0; j < currentList.Count; j++)
            {
                faceUpCards.Add(currentList[j]);
            }
        }
        Debug.Log("faceUpCards count: " + faceUpCards.Count);
        return faceUpCards;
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
}