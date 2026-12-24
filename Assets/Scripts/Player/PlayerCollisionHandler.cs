using UnityEngine;

public class PlayerCollisionHandler : MonoBehaviour
{

    [SerializeField] Animator animator;
    [SerializeField] float adjustChangeMoveSpeedAmount = 2f;

    float collisionCoolDown=2f;
    float coolTimer=0f;
    const string hitString="Hit";

    void Update()
    {
        coolTimer+=Time.deltaTime;
    }
    void OnCollisionEnter(Collision other)
    {
        if(coolTimer<collisionCoolDown) return;
        GlobalManager.Instance.levelGenerator.changMoveSpeedAmount(-adjustChangeMoveSpeedAmount);
        animator.SetTrigger(hitString);
        coolTimer=0;
    }
}
