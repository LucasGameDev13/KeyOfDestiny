using UnityEngine;

public class EntityAnimatorController : MonoBehaviour
{
    protected Animator animator;

    #region Properties

    public Animator Animator => animator;

    #endregion

    protected virtual void Awake()
    {
        animator = GetComponent<Animator>();
    }
}
