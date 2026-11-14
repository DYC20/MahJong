using System;
using System.Collections.Generic;
using UnityEngine;

public class GetOutlineColor : MonoBehaviour
{
    private MaterialTransition materialTransition;
    [ColorUsage(true, true)]
    private List<Color> materialColorsList = new List<Color>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Transform sibling = transform.parent?.Find("GlowOutline");
        materialTransition = sibling.gameObject.GetComponent<MaterialTransition>();
        DuplicateAvailableColors();
    }

    private void DuplicateAvailableColors()
    {
        List<Color> colorList = materialTransition.PropertiesColorsList;
        for (int i = 0; i < colorList.Count - 1; i++)
        {
            Color currentColor = colorList[i];
            materialColorsList.Add(currentColor);
        }
    }

    public Color GetSelectedColor(int index)
    {
        Debug.Log("GetSelectedColor() materialColorList: " + materialColorsList.Count);
        Color selectedColor = new Color();
        for (int i = 0; i < materialColorsList.Count; i++)
        {
            if (i == index)
            {
                selectedColor = materialColorsList[i];
                Debug.Log("FetSelectedColor Index: " + i);
                Debug.Log("FetSelectedColor Color: " + selectedColor);
                return selectedColor;
            }
        }
        Debug.LogError("GetSelectedColor() called with an invalid index");
        return selectedColor;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
