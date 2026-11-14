using UnityEngine;
using UnityEngine.UI;

public class SelectionPSManager : MonoBehaviour
{
    [ColorUsage(true, true)]
    private Color selectionColor;
    //[SerializeField] Image outlineRenderer;
    [SerializeField] private Material selectionPSMaterial;
    private ParticleSystem  selectionParticles;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        selectionColor = new Color(255, 255, 255, 255);
        selectionParticles = GetComponent<ParticleSystem>();
        //selectionPSMaterial = new Material(selectionParticles.GetComponent<Renderer>().GetComponent<Material>());
    }

    public void AsignColor(Color color)
    {
        selectionColor = color;
        selectionPSMaterial.SetColor("_Color", selectionColor);
    }

    public void PlayFX()
    {
        selectionParticles.Play();
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
