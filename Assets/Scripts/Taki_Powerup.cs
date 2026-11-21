using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Taki_Powerup : MonoBehaviour
{
    [SerializeField] private Card_SO takiSO;
    private CanvasManager canvasManager;
    private SelectionManeger selectionManeger;

    void Start()
    {
        canvasManager = CanvasManager.instance;
        selectionManeger = SelectionManeger.instance;
        if (canvasManager == null)
                Debug.LogError("Taki_Powerup canvas manager not found!");
    }

    public void TryApplyTaki()
    {
        StartCoroutine(ApplyTaki());
    }
    private IEnumerator ApplyTaki()
    {
        Debug.Log("Applying taki");
        List<CardManager> faceUpCards = canvasManager.AllFaceUpCards();
        for (int i = 0; i < faceUpCards.Count; i++)
        {
            CardManager card = faceUpCards[i];
            card.AssignCard(takiSO);
            selectionManeger.SelectedCards.Add(card);
            selectionManeger.PerformSelection();
        }

        yield return new WaitUntil(() => selectionManeger.FinishedSelection);
        selectionManeger.FinishedSelection = false;
        selectionManeger.CheckValues();
    }
    

    // Update is called once per frame
    void Update()
    {
        
    }
}
