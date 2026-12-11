using System.Collections;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public CircleCollider2D magnetCollider;
    public float magnetDuration = 10f;
    public float magnetCooldown = 20f;
    private bool magnetActive = false;
    public float dashDistance = 5f;
    public float dashDuration = 0.2f;
    public float dashReturnDuration = 2f;
    public float dashCooldown = 10f;
    private bool dashActive = false;
    private bool dashOnCooldown = false;
    private bool displayingAbility = false;

    public TMP_Text potionNameText;
    public TMP_Text potionQuantityText;
    public GameObject PotionDisplay;

    public GameObject doubleCoinsImage;
    public GameObject speedSlowImage;
    public GameObject shieldImage;
    public enum PotionType
    {
        None,
        DoubleCoins,
        SpeedSlow,
        Shield
    }

    public PotionType selectedPotion = PotionType.None;
    private KeyCode potionKeycode;
    //Potion quantities
    public int doubleCoinsQuantity;
    public int speedSlowQuantity;
    public int shieldQuantity;

    //Active potion effects
    private bool doubleCoinsActive = false;
    private bool speedSlowActive = false;
    private bool shieldActive = false;

    //Potion durations
    public float speedSlowDuration = 30f;
    public float shieldDuration = 30f;


    public bool hasDoubleJumped = false;
    public LevelManager levelManager;
    public CharacterData characterData;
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

        magnetCollider.enabled = false;
    }

    void Start()
    {

        //Loads the player's saved potion keybind.
        Enum.TryParse(
            PlayerPrefs.GetString("PotionKey", "Q"),
            out potionKeycode
        );
        LoadPotionInventory();
        UpdatePotionDisplay();
        //Loads the player's saved total score.
        totalScore = PlayerPrefs.GetInt(TOTAL_SCORE_KEY, 0);

        UpdateScoreText();

        //Gets the jump force from the selected character's ScriptableObject.
        if (stateMachine != null &&
    stateMachine.characterData != null)
        {
            characterData = stateMachine.characterData;
            jumpForce = characterData.jumpForce;
        }

        //Loads the player's saved keybinds or uses the defaults.
        Enum.TryParse(
            PlayerPrefs.GetString("JumpKey", "Space"),
            out jumpKeycode
        );

        Enum.TryParse(
            PlayerPrefs.GetString("SlideKey", "W"),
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

        //Allows ability activation when the player is not sliding.
        if (IsKeyPressed(activateKeycode) && !isSliding)
        {
            ActivateAbility();
        }

        //Starts a slide or continues an existing slide.
        if ((IsKeyPressed(slideKeycode) && isGrounded) || isSliding)
        {
            Slide();
        }

        //Switches to the jumping state when falling through the air.
        if (!isGrounded && !isSliding && !displayingAbility &&
            playerBody.linearVelocity.y < -0.1f)
        {
            stateMachine.ChangeState(PlayerState.Jumping);
        }
        //Allows the player to activate their selected potion.
        if (IsKeyPressed(potionKeycode))
        {
            ActivatePotion();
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
        if (!displayingAbility)
        {
            stateMachine.ChangeState(PlayerState.Jumping);
        }
        AudioManager.Instance?.PlayJumpEffect();

        Debug.Log("Player Jumped!");
    }

    private void Die()
    {
        //Triggers the game over state.
        Debug.Log("Player Died!");
        AudioManager.Instance?.PlayDeathEffect();
        Time.timeScale = 1f;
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
            if (!displayingAbility)
            {
                stateMachine.ChangeState(PlayerState.Sliding);
            }
            AudioManager.Instance?.PlaySlideEffect();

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

            //Restores the movement sprite if no ability is active.
            if (!displayingAbility)
            {
                if (isGrounded)
                {
                    stateMachine.ChangeState(PlayerState.Running);
                }
                else
                {
                    stateMachine.ChangeState(PlayerState.Jumping);
                }
            }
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
                if (hasDoubleJumped && displayingAbility)
                {
                    RestoreMovementSprite();
                }
                hasDoubleJumped = false;

                //Switches to running when grounded and not sliding.
                if (!isSliding && !displayingAbility)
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
        //Doubles collected coins while the potion is active.
        if (doubleCoinsActive)
        {
            amount *= 2;
        }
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
            if (!shieldActive && !dashActive)
            {
                Die();
            }
        }

        //Completes the level when collecting a Data Shard.
        if (collision.CompareTag("DataShard"))
        {
            Time.timeScale = 1f;
            AudioManager.Instance?.PlayDataShardCollectEffect();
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

    private void DoubleJump()
    {
        if (!isGrounded && !hasDoubleJumped)
        {
            AudioManager.Instance?.PlayAbilityEffect();
            Jump();

            displayingAbility = true;
            stateMachine.ChangeState(PlayerState.Ability);

            hasDoubleJumped = true;
        }
    }

    private void Dash()
    {
        if (dashActive || dashOnCooldown)
            return;
        AudioManager.Instance?.PlayAbilityEffect();
        StartCoroutine(AbilitySpriteTimer(dashDuration + dashReturnDuration));
        StartCoroutine(DashTimer());
    }
    private IEnumerator DashTimer()
    {
        dashActive = true;
        dashOnCooldown = true;

        float originalX = playerBody.position.x;
        float targetX = originalX + dashDistance;
        float elapsedTime = 0f;

        //Quickly moves the player forward.
        while (elapsedTime < dashDuration)
        {
            elapsedTime += Time.deltaTime;

            float newX = Mathf.Lerp(
                originalX,
                targetX,
                elapsedTime / dashDuration
            );

            playerBody.position = new Vector2(
                newX,
                playerBody.position.y
            );

            yield return null;
        }

        elapsedTime = 0f;

        //Gradually returns the player to their original horizontal position.
        while (elapsedTime < dashReturnDuration)
        {
            elapsedTime += Time.deltaTime;

            float newX = Mathf.Lerp(
                targetX,
                originalX,
                elapsedTime / dashReturnDuration
            );

            playerBody.position = new Vector2(
                newX,
                playerBody.position.y
            );

            yield return null;
        }

        dashActive = false;

        yield return new WaitForSeconds(dashCooldown);

        dashOnCooldown = false;
    }
    private void ActivateMagnet()
    {
        if (magnetActive)
            return;

        AudioManager.Instance?.PlayAbilityEffect();
        StartCoroutine(MagnetTimer());
    }

    // Controls the duration of the magnet ability.
    private IEnumerator MagnetTimer()
    {
        magnetActive = true;
        magnetCollider.enabled = true;

        displayingAbility = true;
        stateMachine.ChangeState(PlayerState.Ability);

        yield return new WaitForSecondsRealtime(magnetDuration);

        magnetCollider.enabled = false;
        RestoreMovementSprite();

        yield return new WaitForSecondsRealtime(magnetCooldown);

        magnetActive = false;
    }

    private void ActivateAbility()
    {
        switch (characterData.abilityType)
        {
            case CharacterData.AbilityType.DoubleJump:
                DoubleJump();
                break;

            case CharacterData.AbilityType.Dash:
                Dash();
                break;

            case CharacterData.AbilityType.Magnet:
                ActivateMagnet();
                break;
        }
    }
    private void LoadPotionInventory()
    {
        doubleCoinsQuantity = PlayerPrefs.GetInt("DoubleCoins", 0);
        speedSlowQuantity = PlayerPrefs.GetInt("SpeedSlow", 0);
        shieldQuantity = PlayerPrefs.GetInt("Shield", 0);
    }
    private void UpdatePotionDisplay()
    {
        //Skips updating the potion display in scenes without a potion HUD.
    if (doubleCoinsImage == null ||
        speedSlowImage == null ||
        shieldImage == null ||
        potionNameText == null ||
        potionQuantityText == null ||
        PotionDisplay == null)
    {
        return;
    }

    doubleCoinsImage.SetActive(false);
    speedSlowImage.SetActive(false);
    shieldImage.SetActive(false);
        switch (selectedPotion)
        {
            case PotionType.DoubleCoins:
                potionNameText.text = "Double Coins";
                potionQuantityText.text = doubleCoinsQuantity.ToString();
                doubleCoinsImage.SetActive(true);
                break;

            case PotionType.SpeedSlow:
                potionNameText.text = "Speed Slow";
                potionQuantityText.text = speedSlowQuantity.ToString();
                speedSlowImage.SetActive(true);
                break;

            case PotionType.Shield:
                potionNameText.text = "Shield";
                potionQuantityText.text = shieldQuantity.ToString();
                shieldImage.SetActive(true);
                break;

            case PotionType.None:
                potionNameText.text = "None";
                potionQuantityText.text = "0";
                PotionDisplay.SetActive(false);
                break;

        }
    }
    private void ActivatePotion()
    {
        
        switch (selectedPotion)
        {
            case PotionType.DoubleCoins:
                ActivateDoubleCoins();
                break;

            case PotionType.SpeedSlow:
                ActivateSpeedSlow();
                break;

            case PotionType.Shield:
                ActivateShield();
                break;
        }
        UpdatePotionDisplay();
    }

    private void ActivateDoubleCoins()
    {
        //Prevents activation if none are owned or already active.
        if (doubleCoinsQuantity <= 0 || doubleCoinsActive)
            return;

        //Consumes one potion.
        doubleCoinsQuantity--;

        //Saves the remaining quantity.
        AudioManager.Instance?.PlayPotionEffect();
        PlayerPrefs.SetInt("DoubleCoins", doubleCoinsQuantity);
        PlayerPrefs.Save();

        //Activates double coins for the remainder of the level.
        doubleCoinsActive = true;
    }


    private void ActivateSpeedSlow()
    {
        //Prevents activation if none are owned or already active.
        if (speedSlowQuantity <= 0 || speedSlowActive)
            return;

        //Consumes one potion.
        speedSlowQuantity--;

        //Saves the remaining quantity.
        PlayerPrefs.SetInt("SpeedSlow", speedSlowQuantity);
        PlayerPrefs.Save();

        AudioManager.Instance?.PlayPotionEffect();

        //Activates the potion.
        speedSlowActive = true;
        Time.timeScale = 0.5f;

        //Starts the potion timer.
        StartCoroutine(PotionTimer(
            PotionType.SpeedSlow, speedSlowDuration));
    }

    private void ActivateShield()
    {
        //Prevents activation if none are owned or already active.
        if (shieldQuantity <= 0 || shieldActive)
            return;

        //Consumes one potion.
        shieldQuantity--;

        //Saves the remaining quantity.
        PlayerPrefs.SetInt("Shield", shieldQuantity);
        PlayerPrefs.Save();

        AudioManager.Instance?.PlayPotionEffect();

        //Activates the shield.
        shieldActive = true;

        //Starts the potion timer.
        StartCoroutine(PotionTimer(
            PotionType.Shield, shieldDuration));
    }
    private IEnumerator PotionTimer(PotionType potion, float duration)
    {
        //Waits for the potion duration.
        yield return new WaitForSecondsRealtime(duration);

        //Disables the appropriate potion effect.
        switch (potion)
        {
            case PotionType.SpeedSlow:
                Time.timeScale = 1f;
                speedSlowActive = false;
                break;

            case PotionType.Shield:
                shieldActive = false;
                break;
        }

        Debug.Log(potion + " has expired!");
    }
    private void RestoreMovementSprite()
    {
        displayingAbility = false;

        if (levelManager != null &&
            (levelManager.currentState == LevelManager.LevelState.Complete ||
             levelManager.currentState == LevelManager.LevelState.GameOver))
            return;

        if (isSliding)
        {
            stateMachine.ChangeState(PlayerState.Sliding);
        }
        else if (isGrounded)
        {
            stateMachine.ChangeState(PlayerState.Running);
        }
        else
        {
            stateMachine.ChangeState(PlayerState.Jumping);
        }
    }
    private IEnumerator AbilitySpriteTimer(float duration)
    {
        displayingAbility = true;
        stateMachine.ChangeState(PlayerState.Ability);

        yield return new WaitForSeconds(duration);

        RestoreMovementSprite();
    }
}
