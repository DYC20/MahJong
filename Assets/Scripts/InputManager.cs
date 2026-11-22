using System;
using System.Collections.Generic;
using UnityEditor.DeviceSimulation;
using UnityEngine;
using UnityEngine.InputSystem;
using DG.Tweening;

public class InputManager : MonoBehaviour
{
    public static InputManager instance;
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
        SingletonCheck();
        DOTween.Init();
        touchInputSystem = new TouchInputSystem();
        canvasManager = CanvasManager.instance;
        if (canvasManager == null)
            Debug.LogError($"{nameof(canvasManager)} is null");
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
                }
            }
        }
    }
    private void EndTouch(InputAction.CallbackContext context)
    {
        
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
