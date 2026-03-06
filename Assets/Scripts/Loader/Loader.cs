using UnityEngine;

public class Loader : MonoBehaviour
{    
    public static Loader Instance { get; private set; }
    public Animator animator;
     void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public async Awaitable CloseLoader()
    {
        animator.Play("Close", 0, 0f);
        while (!animator.GetCurrentAnimatorStateInfo(0).IsName("Close"))
        {
            await Awaitable.NextFrameAsync();
        }
        while (animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1)
        {
            await Awaitable.NextFrameAsync();
        }
    }
    public async Awaitable OpenLoader()
    {
        animator.Play("Open", 0, 0f);
        while (!animator.GetCurrentAnimatorStateInfo(0).IsName("Open"))
        {
            await Awaitable.NextFrameAsync();
        }
        while (animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1)
        {
            await Awaitable.NextFrameAsync();
        }
    }
}
