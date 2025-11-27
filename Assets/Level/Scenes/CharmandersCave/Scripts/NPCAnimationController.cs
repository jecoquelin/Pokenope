using UnityEngine;

public class NPCController : MonoBehaviour
{
    [SerializeField] private Animator animator;
    private static readonly int StartTalkTrigger = Animator.StringToHash("StartTalk");
    
    private void Start()
    {
        if (animator == null)
            animator = GetComponentInChildren<Animator>();
    }
    
    public void PlayTalkAnimation()
    {
        if (animator != null)
            animator.SetTrigger(StartTalkTrigger);
    }
}