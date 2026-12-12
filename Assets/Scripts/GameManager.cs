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
    private int overAllNuberOfMatchedCards;
    public int GetoverAllNumberOfMatchedCards => overAllNuberOfMatchedCards;
    Card_SO.CardNumber lastMatchNumber = new Card_SO.CardNumber();
    Card_SO.CardType lastMatchType = new Card_SO.CardType();
    BalanceState state = new BalanceState();
    
    private enum BalanceState
    {
        hasDebt,
        hasCredit,
        balanced
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        SingletonCheck();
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

    private void Inisialize()
    {
        lastMatchNumber = Card_SO.CardNumber.N_A;
        lastMatchType = Card_SO.CardType.N_A;
        points = 0;
        overAllNuberOfMatchedCards = 0;
        state = BalanceState.balanced;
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
        Debug.LogWarning("numberMatchMultiplier: " + numberMatchMultiplier + " typeMatchMultiplier: " + typeMatchMultiplier
        + " regularCardValue: " + regularCardValue  + " cardsMatchedAmount: " + arg.cardsMatchedAmount + " state: " + state);
        scoreText.text = points.ToString();
        lastMatchNumber = currentNumber;
        lastMatchType = currentType;
        overAllNuberOfMatchedCards += arg.cardsMatchedAmount;
        Debug.Log("matched Cards in GM: " + overAllNuberOfMatchedCards);
    }

    public void SubtractPoints(int amount)
    {
        points -= amount;
        if (points < 0)
            state = BalanceState.hasDebt;
        if (points > 0)
            state = BalanceState.hasCredit;
        if (points == 0)
            state = BalanceState.balanced;
    }
    
    

    // Update is called once per frame
    void Update()
    {
        if (state == BalanceState.hasDebt)
        {
            points -= regularCardValue/4;
        }
    }
}
