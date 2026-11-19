
using System;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerController : MonoBehaviour
{
    public LevelManager levelManager;
    public PlayerStateMachine stateMachine;

    private const string TOTAL_SCORE_KEY = "TotalScore";

    public int totalScore = 0;
    public int currentScore = 0;

    public float deathY = -6f;

    public TMP_Text totalCoinScoreText;
    public TMP_Text currentCoinScoreText;

    public float xScalerForPlayer = .05f;
    public float yScalerForPlayer = .05f;

    private KeyCode jumpKeycode;
    private KeyCode slideKeycode;
    private KeyCode activateKeycode;

    public float jumpForce = 12f;
    public float slideDuration = 0.75f;

    private Rigidbody2D playerBody;
    private SpriteRenderer playerSpriteRenderer;
    private BoxCollider2D playerCollider;

    private bool isGrounded;
    private bool isSliding;

    private float slideTimer;

    private Vector3 originalScale;
    private Vector3 originalSpritePosition;

    private Vector2 originalColliderSize;
    private Vector2 originalColliderOffset;

    void Awake()
    {
        //Gets the player's required components.
        playerBody = GetComponent<Rigidbody2D>();
        playerSpriteRenderer = GetComponentInChildren<SpriteRenderer>();
        playerCollider = GetComponent<BoxCollider2D>();

        stateMachine = GetComponent<PlayerStateMachine>();

        //Saves the original sprite scale and position.
        originalScale = playerSpriteRenderer.transform.localScale;
        originalSpritePosition = playerSpriteRenderer.transform.localPosition;

        //Saves the original collider size and offset.
        originalColliderSize = playerCollider.size;
        originalColliderOffset = playerCollider.offset;
    }

    void Start()
    {

        //Loads the player's saved total score.
        totalScore = PlayerPrefs.GetInt(TOTAL_SCORE_KEY, 0);

        UpdateScoreText();

        //Gets the jump force from the selected character's ScriptableObject.
        if (stateMachine != null &&
            stateMachine.characterData != null)
        {
            jumpForce = stateMachine.characterData.jumpForce;
        }

        //Loads the player's saved keybinds or uses the defaults.
        Enum.TryParse(
            PlayerPrefs.GetString("JumpKey", "Space"),
            out jumpKeycode
        );

        Enum.TryParse(
            PlayerPrefs.GetString("SlideKey", "LeftShift"),
            out slideKeycode
        );

        Enum.TryParse(
            PlayerPrefs.GetString("ActivateKey", "E"),
            out activateKeycode
        );
    }

    void Update()
    {
        // Only checks level state if a LevelManager exists.
        if (levelManager != null &&
            levelManager.currentState != LevelManager.LevelState.Running &&
            levelManager.currentState != LevelManager.LevelState.Ending)
        {
            return;
        }

        //Allows jumping when grounded and not sliding.
        if (IsKeyPressed(jumpKeycode) && isGrounded && !isSliding)
        {
            Jump();
        }

        //Allows ability activation when grounded and not sliding.
        if (IsKeyPressed(activateKeycode) && isGrounded && !isSliding)
        {
            Activate();
        }

        //Starts a slide or continues an existing slide.
        if ((IsKeyPressed(slideKeycode) && isGrounded) || isSliding)
        {
            Slide();
        }

        //Switches to the jumping state when falling through the air.
        if (!isGrounded && !isSliding &&
            playerBody.linearVelocity.y < -0.1f)
        {
            stateMachine.ChangeState(PlayerState.Jumping);
        }

        //Kills the player if they fall below the death boundary.
        if (transform.position.y < deathY)
        {
            Die();
        }
    }

    private void Jump()
    {
        isGrounded = false;

        //Applies upward velocity while preserving horizontal movement.
        playerBody.linearVelocity = new Vector2(
            playerBody.linearVelocity.x,
            jumpForce
        );

        //Switches to the jumping animation state.
        stateMachine.ChangeState(PlayerState.Jumping);

        Debug.Log("Player Jumped!");
    }

    private void Activate()
    {
        //Placeholder for the selected character's ability.
        Debug.Log("Player has activated their ability!");
    }

    private void Die()
    {
        //Ends the level and reloads the current scene.
        Debug.Log("Player Died!");
        levelManager.GameOver();

    }

    private void Slide()
    {
        if (!isSliding)
        {
            if (!isGrounded)
                return;

            //Starts the slide and sets its duration.
            isSliding = true;
            slideTimer = slideDuration;

            //Switches to the sliding animation state.
            stateMachine.ChangeState(PlayerState.Sliding);

            //Adjusts the sprite's scale and position for sliding.
            playerSpriteRenderer.transform.localScale = new Vector3(
                xScalerForPlayer,
                yScalerForPlayer,
                originalScale.z
            );

            playerSpriteRenderer.transform.localPosition = new Vector3(
                playerSpriteRenderer.transform.localPosition.x,
                -2.08125f,
                playerSpriteRenderer.transform.localPosition.z
            );

            //Reduces the collider height by half.
            playerCollider.size = new Vector2(
                originalColliderSize.x,
                originalColliderSize.y / 2f
            );

            //Moves the collider downward to keep it near the player's feet.
            playerCollider.offset = new Vector2(
                originalColliderOffset.x,
                originalColliderOffset.y - originalColliderSize.y / 4f
            );

            Debug.Log("Player Slid!");
        }

        //Decreases the remaining slide duration.
        slideTimer -= Time.deltaTime;

        if (slideTimer <= 0)
        {
            //Restores the sprite's original scale and position.
            playerSpriteRenderer.transform.localScale = originalScale;
            playerSpriteRenderer.transform.localPosition =
                originalSpritePosition;

            //Restores the collider's original size and offset.
            playerCollider.size = originalColliderSize;
            playerCollider.offset = originalColliderOffset;

            isSliding = false;

            //Returns to running if grounded, otherwise switches to jumping.
            stateMachine.ChangeState(
                isGrounded ? PlayerState.Running : PlayerState.Jumping
            );
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        //Checks if the player has landed on a surface.
        CheckGround(collision);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        //Continues checking ground contact while touching a collider.
        CheckGround(collision);
    }

    private void CheckGround(Collision2D collision)
    {
        //Ignores ground detection while the player is moving upward.
        if (playerBody.linearVelocity.y > 0.1f)
            return;

        //Checks contact normals to identify surfaces beneath the player.
        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (contact.normal.y > 0.5f)
            {
                isGrounded = true;

                //Switches to running when grounded and not sliding.
                if (!isSliding)
                {
                    stateMachine.ChangeState(PlayerState.Running);
                }

                return;
            }
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        //Marks the player as airborne when a collision ends.
        isGrounded = false;
    }

    public void AddScore(int amount)
    {
        //Adds collected points to the total and current level scores.
        totalScore += amount;
        currentScore += amount;

        Debug.Log("Score: " + totalScore);

        //Saves the updated total score.
        PlayerPrefs.SetInt(TOTAL_SCORE_KEY, totalScore);
        PlayerPrefs.Save();

        UpdateScoreText();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //Kills the player when touching an obstacle.
        if (collision.CompareTag("Obstacle"))
        {
            Die();
        }

        //Completes the level when collecting a Data Shard.
        if (collision.CompareTag("DataShard"))
        {
            levelManager.CompleteLevel();
            Destroy(collision.gameObject);
        }
    }

    private void UpdateScoreText()
    {
        //Updates the total score displayed on the UI.
        if (totalCoinScoreText != null)
        {
            totalCoinScoreText.text = totalScore.ToString();
        }

        //Updates the current level score displayed on the UI.
        if (currentCoinScoreText != null)
        {
            currentCoinScoreText.text = currentScore.ToString();
        }
    }

    public static int GetTotalScore()
    {
        //Gets the player's saved total score
        return PlayerPrefs.GetInt(TOTAL_SCORE_KEY, 0);
    }


    private bool IsKeyPressed(KeyCode keycode)
    {
        //Checks for supported mouse button inputs.
        if (Mouse.current != null)
        {
            if (keycode == KeyCode.Mouse0)
                return Mouse.current.leftButton.wasPressedThisFrame;

            if (keycode == KeyCode.Mouse1)
                return Mouse.current.rightButton.wasPressedThisFrame;

            if (keycode == KeyCode.Mouse2)
                return Mouse.current.middleButton.wasPressedThisFrame;
        }

        //Converts saved KeyCode values into Input System keys.
        string keyName = keycode.ToString();

        //Handles the different naming convention for the Enter key.
        if (keycode == KeyCode.Return)
            keyName = "Enter";

        //Checks whether the assigned keyboard key was pressed this frame.
        if (Enum.TryParse(keyName, true, out Key key))
        {
            return Keyboard.current != null &&
                   Keyboard.current[key].wasPressedThisFrame;
        }

        return false;
    }
}
