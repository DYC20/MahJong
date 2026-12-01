using UnityEngine;
using UnityEngine.UI;

public class SelectionPSManager : MonoBehaviour
{
    [ColorUsage(true, true)]
    private Color selectionColor;
    //[SerializeField] Image outlineRenderer;
    [SerializeField] private Material selectionPSMaterial;
    private Material newMaterial;
    private ParticleSystem  selectionParticles;
    public ParticleSystem SelectionPS => selectionParticles;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        selectionColor = new Color(255, 255, 255, 255);
        selectionParticles = GetComponent<ParticleSystem>();
        selectionPSMaterial = new Material(selectionPSMaterial);
    }

    public void AsignColor(Color color)
    {
        gameObject.GetComponent<Renderer>().material = selectionPSMaterial;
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
