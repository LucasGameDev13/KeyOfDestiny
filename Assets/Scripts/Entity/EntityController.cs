using UnityEngine;

public class EntityController : MonoBehaviour
{
    protected EntityMovementController movementController;
    protected EntityCollisionController collisionController;
    protected EntityAnimatorController animatorController;
    protected EntityStatesController statesController;

    public EntityMovementController MovementController { get { return movementController; } }
    public EntityCollisionController CollisionController { get { return collisionController; } }
    public EntityAnimatorController AnimatorController { get { return animatorController; } }
    public EntityStatesController StatesController { get { return statesController; } }

    protected virtual void Awake()
    {
        movementController = GetComponent<EntityMovementController>();
        collisionController = GetComponent<EntityCollisionController>();
        animatorController = GetComponentInChildren<EntityAnimatorController>();
        statesController = GetComponent<EntityStatesController>();
    }
}
