using UnityEngine;

public class Coin : PickUp
{
    ScoreManager scoreManager;
    

    [SerializeField] int scoreIncrease = 100;


    public void Init(ScoreManager scoreManager)
    {
        this.scoreManager = scoreManager;
    }

    protected override void OnPickUp()
    {
        scoreManager.IncreaseScore(scoreIncrease);
        
    }

}
