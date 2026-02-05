using UnityEngine;

public class Apple : PickUp
{
    [SerializeField] float maxSpeedAmountChange = 3f;

    public void Init(LevelGenerator levelGenerator)
    {
        this.levelGenerator = levelGenerator;
    }

    protected override void OnPickUp()
    {
        levelGenerator.changeChunkMoveSpeed(maxSpeedAmountChange);
    }

}
