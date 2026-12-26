using UnityEngine;

public class Apple : Pickup
{
    [SerializeField] float adjustChangeMoveSpeedAmount = 3f;
    protected override void onPickup()
    {
        Debug.Log("Power Up");
        GlobalManager.Instance.levelGenerator.changMoveSpeedAmount(adjustChangeMoveSpeedAmount);
    }
}
