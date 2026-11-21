using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class MaterialTransition : MonoBehaviour
{
    [SerializeField] private List<string> propertiesNames = new List<string>();
    [SerializeField] private float lerpSpeed = 1.0f;
    [ColorUsage(true, true)]
    [SerializeField] private List<Color>  propertiesColorsList = new List<Color>();
    public List<Color> PropertiesColorsList => propertiesColorsList;
    private readonly List<int> propertiesID = new List<int>();
    private Image image;
    private Material newMaterial;
    public Material NewMaterial => newMaterial;
    private bool isSelected = false;
    private bool prevISSelected = false;
    public bool IsSelected { get => isSelected; set => isSelected = value;}
    public event Action FinishedSelection;
    
    void Start()
    {
        prevISSelected = IsSelected;
        propertiesID.Clear();
        image = GetComponent<Image>();
        newMaterial = new Material(image.material);
        image.material = newMaterial;
        for (int i = 0; i < propertiesNames.Count; i++)
        {
            string currentName = propertiesNames[i];
            propertiesID.Add(Shader.PropertyToID(currentName));
        }
    }

    public IEnumerator SelectMaterial(int selectionIndex)
    {
        for (int i = 0; i < propertiesID.Count; i++)
        {
            string currentName = propertiesNames[i];
            int propertyIndex = newMaterial.shader.FindPropertyIndex(currentName);
            ShaderPropertyType propertyType = newMaterial.shader.GetPropertyType(propertyIndex);

            switch (propertyType)
            {
                case ShaderPropertyType.Float:
                    float startValue = newMaterial.GetFloat(propertiesID[i]);
                    float endValue = newMaterial.GetFloat(propertiesID[i])+1f;
                    newMaterial.SetFloat(propertiesID[i], Mathf.Lerp(startValue, endValue,
                        lerpSpeed));
                    Debug.Log("material float value on select" + newMaterial.GetFloat(propertiesID[i]));
                    break;
                case ShaderPropertyType.Color:
                    newMaterial.SetColor(propertiesID[i], propertiesColorsList[selectionIndex]);
                    break;
            }
        }
        yield return new WaitForSeconds(lerpSpeed);
        isSelected =  true;
        FinishedSelection?.Invoke();
        //Debug.LogError("IsSelected: " + isSelected);
    }
    public IEnumerator UnselectMaterial()
    {
        for (int i = 0; i < propertiesID.Count; i++)
        {
            string currentName = propertiesNames[i];
            int propertyIndex = newMaterial.shader.FindPropertyIndex(currentName);
            ShaderPropertyType propertyType = newMaterial.shader.GetPropertyType(propertyIndex);

            switch (propertyType)
            {
                case ShaderPropertyType.Float:
                    float startValue = newMaterial.GetFloat(propertiesID[i]);
                    float endValue = newMaterial.GetFloat(propertiesID[i])-1f;
                    newMaterial.SetFloat(propertiesID[i], Mathf.Lerp(startValue, endValue,
                        lerpSpeed));
                    break;
            }
//            Debug.Log("material float value on deselect" + newMaterial.GetFloat(propertiesID[i]));
        }
        yield return new WaitForSeconds(lerpSpeed);
    }


    void Update()
    {
        bool currentIsSelected = IsSelected;
        if (!prevISSelected == IsSelected)
        {
            Debug.LogWarning(
                $"{gameObject.name} | " +
                $"{newMaterial.name} (ID {newMaterial.GetInstanceID()}) | " +
                $"{nameof(IsSelected)}: {prevISSelected} → {IsSelected}");
        }
        prevISSelected = currentIsSelected;
    }
}
