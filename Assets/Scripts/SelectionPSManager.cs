using UnityEngine;
using UnityEngine.UI;

public class SelectionPSManager : MonoBehaviour
{
    [ColorUsage(true, true)]
    private Color selectionColor;
    [SerializeField] Image outlineRenderer;
    private Material selectionPSMaterial;
    private ParticleSystem  selectionParticles;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        selectionColor = new Color(255, 255, 255, 255);
        selectionPSMaterial = new Material(outlineRenderer.GetComponentInParent<Image>().material);
        selectionParticles = GetComponent<ParticleSystem>();
    }

    public void AsignColor(Color color)
    {
        selectionColor = color;
        selectionPSMaterial.color = color;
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
