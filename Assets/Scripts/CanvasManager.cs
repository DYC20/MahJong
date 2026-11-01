using System.Collections.Generic;
using UnityEngine;

public class CanvasManager : MonoBehaviour
{
    public static CanvasManager instance;
    [SerializeField] private List<Canvas> canvasesList = new List<Canvas>();
    public List<Canvas> GetCanvases { get { return canvasesList; } }

    private void Awake()
    {
        instance = this;
    }
}