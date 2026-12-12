using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class BPColor : MonoBehaviour
{
    GameManager gameManager;
    SelectionManeger selectionManeger;
    [SerializeField] private float lerpTime = 0.5f;
    [SerializeField] private int toSecondeColor = 4;
    [SerializeField] private int toThirdColor = 10;
    [SerializeField] private int maxNumberCards;
    [SerializeField] private Color color_01;
    [SerializeField] private Color color_02;
    [SerializeField] private Color color_03;
    [SerializeField] private Image image;
    [SerializeField] private Slider slider;
    [SerializeField] private ParticleSystem particle;
     Material material;
     [Header("ColorTween")]
     [SerializeField] private float colorDuration = 0.5f;
     [SerializeField] private Ease colorEase = Ease.Linear;
     private bool color02Done = false;
     private bool color03Done = false;
     
     [Header("BarTween")]
     [SerializeField] private float barValueDuration = 0.5f;
     [SerializeField] private Ease barValueEase = Ease.Linear;
     [SerializeField] private float barShakeDuration = 0.5f;
     [SerializeField] private float barShakeStrength = 0.5f;
     [SerializeField] private float barShakeRandomness = 1f;
     [SerializeField] private int barShakeVibrato = 1;
     [SerializeField] private Ease barShakeEase = Ease.Linear;

    private void Start()
    {
        gameManager = GameManager.instance;
        selectionManeger = SelectionManeger.instance;
        selectionManeger.OnMatchFound += HandleSlider;
        image.color = color_01;
        slider.value = 0.1f;
        material = new Material(image.material);
    }

    private void Update()
    {

    }

    private void HandleSlider(object sender, SelectionManeger.OnMatchFoundArg arg)
    {
        LerpSlider();
    }

    private void LerpSlider()
    {
        Transform pbOutline = slider.gameObject.transform;
        float targetValue = slider.value;
        float endValue = gameManager.GetoverAllNumberOfMatchedCards;
        
        Sequence seq = DOTween.Sequence();
        //seq.Kill();
        seq.Append(slider.DOValue(endValue, barValueDuration).SetEase(barValueEase))
            .Append(pbOutline.DOShakeScale(barShakeDuration, barShakeStrength, barShakeVibrato, barShakeRandomness, true))
            .Join(pbOutline.DOShakeRotation(barShakeDuration, barShakeStrength, barShakeVibrato, barShakeRandomness, true))
            .AppendCallback(() => Debug.Log("Slidre value: " + slider.value + " matched Cards: " + gameManager.GetoverAllNumberOfMatchedCards));

        if (endValue >= toSecondeColor && color02Done == false)
        {
            //StartCoroutine(LerpColor(color_02));
            Seq(color_02);
            color02Done = true;
        }

        if (endValue >= toThirdColor && color03Done == false)
        {
            //StartCoroutine(LerpColor(color_03));
            Seq(color_03);
            color03Done = true;
        }
            
        
    }

    private void Seq(Color color)
    {
        //Color targetColor = image.color;
        Sequence seq = DOTween.Sequence();
        //seq.Kill();
        seq.Append(image.DOColor(color, colorDuration).SetEase(colorEase))
            .AppendCallback(() => particle.Play());
        Debug.Log("finished seq");
    }
    
    private IEnumerator LerpColor( Color endColor)
    {
        Color targetColor = image.color;
        for (float t = 0; t < lerpTime; t += Time.deltaTime )
        {
            image.color = Color.Lerp(targetColor, endColor, t / lerpTime);
            yield return null;
        }
        image.color = endColor;
    }
}
