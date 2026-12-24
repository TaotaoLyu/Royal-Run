using UnityEngine;

public class Apple : Pickup
{
    [SerializeField] float adjustChangeMoveSpeedAmount = 3f;
    protected override void onPickup()
    {
        GlobalManager.Instance.levelGenerator.changMoveSpeedAmount(adjustChangeMoveSpeedAmount);
        Debug.Log("Power Up");
    }
}
