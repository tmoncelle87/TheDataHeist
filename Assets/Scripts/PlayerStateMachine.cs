
using System.Numerics;
using UnityEngine;

public enum PlayerState
{
    Running,
    Jumping,
    Sliding,
    Completed
}

public class PlayerStateMachine : MonoBehaviour
{


    public LevelManager levelManager;


    public CharacterData characterData;

    public SpriteRenderer spriteRenderer;
    public Animator animator;

    public AnimationClip baseRunClip;

    [SerializeField]
    private PlayerState displayedState = PlayerState.Running;

    public PlayerState currentState => displayedState;

    private bool initialized = false;

    void Awake()
    {
        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        if (animator == null && spriteRenderer != null)
            animator = spriteRenderer.GetComponent<Animator>();
    }

    void Start()
    {
        if (characterData == null ||
            spriteRenderer == null ||
            animator == null ||
            animator.runtimeAnimatorController == null)
        {
            Debug.LogError("Player State Machine is missing references!");
            enabled = false;
            return;
        }

        //Loads the selected character's running animation if the
        //level is not complete and the required animations exist.
        if (baseRunClip != null
            && characterData != null
            && characterData.runAnimation != null
            && (levelManager == null ||
                levelManager.currentState != LevelManager.LevelState.Complete))
        {
            AnimatorOverrideController controller =
                new AnimatorOverrideController(
                    animator.runtimeAnimatorController
                );

            controller[baseRunClip.name] = characterData.runAnimation;

            animator.runtimeAnimatorController = controller;
        }

        ChangeState(PlayerState.Running);
    }

    public void ChangeState(PlayerState newState)
    {
        if (initialized && currentState == newState)
            return;

        if (characterData == null ||
            animator == null ||
            spriteRenderer == null)
            return;

        displayedState = newState;
        initialized = true;

        switch (currentState)
        {
            case PlayerState.Running:
                Run();
                break;

            case PlayerState.Jumping:
                Jump();
                break;

            case PlayerState.Sliding:
                Slide();
                break;

            case PlayerState.Completed:
                Complete();
                break;
        }

        Debug.Log("Player State Changed To: " + currentState);
    }

    private void Complete()
    {
        //Stops the player's running animation.
        animator.enabled = false;

        //Displays the character's default sprite.
        spriteRenderer.sprite = characterData.characterSprite;
    }

    private void Run()
    {
        //Enables and restarts the running animation
        animator.enabled = true;
        animator.Play("Base Layer.Run", 0, 0f);
    }

    private void Jump()
    {
        //Stops the running animation.
        animator.enabled = false;

        //Display the selected character's jump sprite.
        spriteRenderer.sprite = characterData.jumpSprite;
    }

    private void Slide()
    {
        //Stop the running animation.
        animator.enabled = false;

        //Display the selected character's slide sprite.
        spriteRenderer.sprite = characterData.slideSprite;
    }
}
