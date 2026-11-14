using System;
using System.Collections.Generic;
using UnityEditor.DeviceSimulation;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    [SerializeField] private SelectionManeger selectionManeger;
    private TouchInputSystem touchInputSystem;
    private Vector2 firstTouchPosition;
    private Vector2 secondeTouchPosition;
    private CanvasManager canvasManager;
    private CardManager card_01;
    private CardManager card_02;
    private RectTransform rect_01;
    private RectTransform rect_02;
    MaterialTransition mat_01;
    MaterialTransition mat_02;

    private void Awake()
    {
        touchInputSystem = new TouchInputSystem();
        canvasManager = CanvasManager.instance;
        if (canvasManager == null)
            Debug.LogError($"{nameof(canvasManager)} is null");
    }

    private void OnEnable()
    {
        touchInputSystem.Enable();
    }

    private void OnDisable()
    {
        touchInputSystem.Disable();
    }
    void Start()
    {
        touchInputSystem.Touch.Contact.started += pressed => StartTouch(pressed);
        touchInputSystem.Touch.Contact.canceled += unpressed => EndTouch(unpressed);
        Debug.Log("Touch Started");
    }
    private void StartTouch(InputAction.CallbackContext context)
    {
        firstTouchPosition = touchInputSystem.Touch.Position.ReadValue<Vector2>();
        CheckOverlapCard();
//        Debug.Log("Touch Pos: " + firstTouchPosition);
    }

    private void CheckOverlapCard()
    {
        Debug.Log("Check Overlap Card");
        List<CardManager> cards = new List<CardManager>();
        
        if (canvasManager.GetCanvases == null)
        {
            Debug.LogError($"{canvasManager.GetCanvases} canvas are null");
            return;
        }

        foreach (Canvas canvas in canvasManager.GetCanvases)
        {
            cards.AddRange(canvas.GetComponentsInChildren<CardManager>());
        }
        foreach (CardManager card in cards)
        {
            if (card.IsFaceUp)
            {
                RectTransform rect = card.GetComponent<RectTransform>();
                Canvas canvas = card.GetComponentInParent<Canvas>().rootCanvas;

                Camera uiCamera =
                    canvas.renderMode == RenderMode.ScreenSpaceOverlay
                        ? null
                        : canvas.worldCamera;
                bool touchOnRect = RectTransformUtility.RectangleContainsScreenPoint(
                    rect, firstTouchPosition, uiCamera);
                
                if (touchOnRect)
                {
                    selectionManeger.SelectedCards.Add(card);
                    selectionManeger.PerformSelection();
                    return;
                    /*
                    if (rect_01 == rect)
                    {
                        Debug.LogError("rect_01 before Deselect: " + mat_01.IsSelected);
                        if (mat_01.IsSelected)
                        {
                            card.UnselectCard();
                            card_01 = null;
                            rect_01 = null;
                            return;
                        }
                       
                    }
                    else if (rect_02 == rect)
                    {
                        Debug.LogError("if rect==rect_02" + 
                            $"{card_02.name} | " +
                            $"{mat_02.NewMaterial.name} " +
                            $"(ID {mat_02.GetInstanceID()}) | "); 
                        /////BUG FOUND rect_02.gameObject.GetComponentInChildren<MaterialTransition>() is looking for thr  first component and finds Glow_A
                        if (mat_02.IsSelected)
                        {
                            card.UnselectCard();
                            card_02 = null;
                            rect_02 = null;
                            Debug.Log("rect_02 after Unselect: " + rect_02.name);
                            return;
                        }
                    }
                    else if (card_01 == null)
                    {
                        card_01 = card.SelectCard().cardManager;
                        mat_01 = card.SelectCard().materialTransition;
                        rect_01 =  card_01.GetComponent<RectTransform>();
                        /*
                        Debug.LogError("if rect_01=null" + 
                                       $"{card_01.name} | " +
                                       $"{mat_01.NewMaterial.name} " +
                                       $"(ID {mat_01.NewMaterial.GetInstanceID()}) | ");
                                       
                        return;
                    }
                    else if  (card_02 == null)
                    {
                        card_02 = card.SelectCard().cardManager;
                        mat_02 = card.SelectCard().materialTransition;
                        rect_02 = card_02.GetComponent<RectTransform>();
                        /*
                        Debug.LogError("if rect_02=null" + 
                                       $"{card_02.name} | " +
                                       $"{mat_02.NewMaterial.name} " +
                                       $"(ID {mat_02.NewMaterial.GetInstanceID()}) | ");
                                       
                        CheckCardsValues();
                    }
                */
                }
            }
        }
    }
/*
    private void CheckCardsValues()
    {
        if (card_01.GetCardValues() == card_02.GetCardValues())
        {
            Debug.LogError("Card values ARE equal" + card_01.GetCardValues());
            card_01.UnselectCard();
            card_02.UnselectCard();
            card_01.Match(true);
            card_02.Match(false);
            card_01 = null;
            card_02 = null;
        }
        else
        {
            Debug.LogError("Card values are NOT equal");
        }

    }
*/
    private void EndTouch(InputAction.CallbackContext context)
    {
        
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
