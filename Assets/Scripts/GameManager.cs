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
    private int lastMatchIndex = 1;
    Card_SO.CardNumber lastMatchNumber = new Card_SO.CardNumber();
    Card_SO.CardType lastMatchType = new Card_SO.CardType();
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        instance = this;
    }

    private void Inisialize()
    {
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
        if (currentType == lastMatchType && arg.MatchIndex != lastMatchIndex)
        {
            typeMatchMultiplier = typeMatchValue;
        }
        else typeMatchMultiplier = 1;
        
        Card_SO.CardNumber currentNumber = arg.cardNumber;
        if (currentNumber == lastMatchNumber && arg.MatchIndex != lastMatchIndex)
        {
            numberMatchMultiplier = numberMatchValue;
        }
        else numberMatchMultiplier = 1;
        
        points += arg.matchAmount * regularCardValue * numberMatchMultiplier * numberMatchMultiplier;
        scoreText.text = points.ToString();
        lastMatchNumber = currentNumber;
        lastMatchType = currentType;
        lastMatchIndex = arg.MatchIndex;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
