using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    [SerializeField] private TMPro.TextMeshProUGUI scoreText;
    [SerializeField] private int regularCardValue;
    [SerializeField] private int typeMatchValue;
    [SerializeField] private int numberMatchValue;
    private SelectionManeger selectionManeger;
    private int points;
    private int typeMatchMultiplier;
    private int numberMatchMultiplier;
    private int matchIndex;
    private int lastMatchIndex;
    Card_SO.CardNumber lastMatchNumber = new Card_SO.CardNumber();
    Card_SO.CardType lastMatchType = new Card_SO.CardType();
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        instance = this;
    }

    private void Inisialize()
    {
        lastMatchNumber = Card_SO.CardNumber.N_A;
        lastMatchType = Card_SO.CardType.N_A;
        points = 0;
        scoreText.text = points.ToString();
    }
    
    void Start()
    {
        selectionManeger = SelectionManeger.instance;
        selectionManeger.OnMatchFound += AddPoints;
        Inisialize();
    }

    private void AddPoints(object sender, SelectionManeger.OnMatchFoundArg arg)
    {
        Card_SO.CardType currentType = arg.cardType;
        if (currentType == lastMatchType )
        {
            typeMatchMultiplier = typeMatchValue;
            Debug.LogWarning("Type Combo: " + lastMatchType);
        }
        else typeMatchMultiplier = 1;
        
        Card_SO.CardNumber currentNumber = arg.cardNumber;
        if (currentNumber == lastMatchNumber)
        {
            numberMatchMultiplier = numberMatchValue;
            Debug.LogWarning("Number Combo: " + lastMatchNumber);
        }
        else numberMatchMultiplier = 1;
        
        points += arg.cardsMatchedAmount * regularCardValue * numberMatchMultiplier * typeMatchMultiplier;
        Debug.LogWarning("numberMatchMultiplier: " + numberMatchMultiplier + " typeMatchMultiplier: " + typeMatchMultiplier);
        scoreText.text = points.ToString();
        lastMatchNumber = currentNumber;
        lastMatchType = currentType;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
