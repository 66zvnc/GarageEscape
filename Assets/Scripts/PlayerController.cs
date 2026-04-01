using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float boostSpeedMultiplier = 2f;
    public float boostDuration = 3f;
    public float boostCooldown = 5f;

    public Transform[] wheels;
    public float wheelRotationFactor = 200f;

    public Image boostBarFillImage;

    public Sprite originalPlayerSprite; 
    public Sprite oiledPlayerSprite;    

    private float _baseMovementSpeed;
    private float _currentSpeedMultiplier = 1f;

    private bool _isBoosting = false;
    private float _boostTimer = 0f;
    private float _cooldownTimer = 0f;

    private GameManager _gameManager;

    private float _cameraHalfWidth;
    private float _playerHalfWidth;

    public float invincibilityDuration = 2f;
    public float flashInterval = 0.1f;
    private bool _isInvincible = false;
    private float _invincibilityTimer = 0f;
    private SpriteRenderer _spriteRenderer;
    private Collider2D _playerCollider; 

    public float slowdownFactor = 0.3f;
    public float slowdownDuration = 0.5f;
    private bool _isSlowed = false;
    private float _slowdownTimer = 0f;

    public float cornerDetectionThreshold = 0.5f; 
    private float _leftCornerStayTimer = 0f;
    private float _rightCornerStayTimer = 0f;

    private bool _isMovingSoundPlaying = false; // Tracks if the 'Whoosh' loop is active

    public float LeftCornerStayTime => _leftCornerStayTimer;
    public float RightCornerStayTime => _rightCornerStayTimer;

    void Start()
    {
        _baseMovementSpeed = moveSpeed;

        _gameManager = FindObjectOfType<GameManager>();
        if (_gameManager == null)
        {
            Debug.LogError("PlayerController: GameManager not found in the scene! Make sure an object with GameManager script exists.");
        }

        _cameraHalfWidth = Camera.main.orthographicSize * Camera.main.aspect;

        _spriteRenderer = GetComponent<SpriteRenderer>();
        _playerCollider = GetComponent<Collider2D>(); 

        if (originalPlayerSprite == null && _spriteRenderer != null)
        {
            originalPlayerSprite = _spriteRenderer.sprite;
        }
        if (originalPlayerSprite == null) Debug.LogError("PlayerController: Original Player Sprite is not assigned or found!");
        if (oiledPlayerSprite == null) Debug.LogWarning("PlayerController: Oiled Player Sprite is not assigned. No visual change will occur on slowdown.");

        if (_spriteRenderer != null)
        {
            _playerHalfWidth = _spriteRenderer.bounds.size.x / 2f;
        }
        else
        {
            Debug.LogWarning("PlayerController: No SpriteRenderer found on PlayerCar. Screen wrapping might be less accurate. Defaulting playerHalfWidth to 0.5f.");
            _playerHalfWidth = 0.5f;
        }

        if (boostBarFillImage != null)
        {
            boostBarFillImage.fillAmount = 1f;
        }

        SetPlayerVisibility(true);
        SetPlayerSprite(originalPlayerSprite); 
    }

    void Update()
    {
        if (_gameManager == null || !_gameManager.IsGamePlaying)
        {
            // Stop movement sound if game ends while it's playing
            if (_isMovingSoundPlaying)
            {
                SoundManager.Instance.StopSound("Whoosh");
                _isMovingSoundPlaying = false;
            }

            if (_isInvincible && _gameManager != null && _gameManager.currentGameState == GameManager.GameState.GameOver)
            {
                SetPlayerVisibility(true);
                SetPlayerSprite(originalPlayerSprite);
                _isInvincible = false;
            }
            if (_isSlowed && _gameManager != null && _gameManager.currentGameState == GameManager.GameState.GameOver)
            {
                EndSlowdown();
            }
            return;
        }

        if (_isInvincible)
        {
            _invincibilityTimer -= Time.deltaTime;
            _spriteRenderer.enabled = (Mathf.FloorToInt(_invincibilityTimer / flashInterval) % 2 == 0);
            
            if (_invincibilityTimer <= 0)
            {
                EndInvincibility();
            }
        }

        if (_isSlowed)
        {
            _slowdownTimer -= Time.deltaTime;
            if (_slowdownTimer <= 0)
            {
                EndSlowdown();
            }
        }

        // --- Player Movement (Left/Right Only) ---
        float horizontalInput = Input.GetAxis("Horizontal");

        // --- Player Movement Sound Logic ---
        // Continuous Whoosh while Moving
        if (Mathf.Abs(horizontalInput) > 0.1f)
        {
            if (!_isMovingSoundPlaying)
            {
                SoundManager.Instance.PlaySound("Whoosh");
                _isMovingSoundPlaying = true;
            }
        }
        else // Player is not moving
        {
            if (_isMovingSoundPlaying)
            {
                SoundManager.Instance.StopSound("Whoosh");
                _isMovingSoundPlaying = false;
            }
        }
        
        float effectiveMoveSpeed = _baseMovementSpeed * _currentSpeedMultiplier; 
        float newX = transform.position.x + horizontalInput * effectiveMoveSpeed * Time.deltaTime;
        float playerY = transform.position.y;

        // Apply horizontal screen wrapping
        if (newX > _cameraHalfWidth + _playerHalfWidth)
        {
            newX = -_cameraHalfWidth - _playerHalfWidth;
        }
        else if (newX < -_cameraHalfWidth - _playerHalfWidth)
        {
            newX = _cameraHalfWidth + _playerHalfWidth;
        }

        transform.position = new Vector2(newX, playerY);

        // --- Corner Camping Logic ---
        float playerEdgeLeft = transform.position.x - _playerHalfWidth;
        float playerEdgeRight = transform.position.x + _playerHalfWidth;
        float screenEdgeLeft = -_cameraHalfWidth;
        float screenEdgeRight = _cameraHalfWidth;

        bool inLeftCorner = (playerEdgeLeft <= (screenEdgeLeft + cornerDetectionThreshold));
        bool inRightCorner = (playerEdgeRight >= (screenEdgeRight - cornerDetectionThreshold));
        
        if (inLeftCorner && !inRightCorner) 
        {
            _leftCornerStayTimer += Time.deltaTime;
            _rightCornerStayTimer = 0f; 
        }
        else if (inRightCorner && !inLeftCorner) 
        {
            _rightCornerStayTimer += Time.deltaTime;
            _leftCornerStayTimer = 0f; 
        }
        else 
        {
            _leftCornerStayTimer = 0f;
            _rightCornerStayTimer = 0f;
        }

        // --- Wheel Rotation Logic ---
        if (wheels != null && wheels.Length > 0)
        {
            float rotationAmount = -horizontalInput * effectiveMoveSpeed * wheelRotationFactor * Time.deltaTime;
            foreach (Transform wheel in wheels)
            {
                wheel.Rotate(0, 0, rotationAmount);
            }
        }

        // --- Boost Mechanic ---
        HandleBoost();

        // Update Boost Bar UI based on boost/cooldown state
        if (boostBarFillImage != null)
        {
            if (_isBoosting)
            {
                boostBarFillImage.fillAmount = _boostTimer / boostDuration;
            }
            else if (_cooldownTimer > 0)
            {
                boostBarFillImage.fillAmount = 1f - (_cooldownTimer / boostCooldown);
            }
            else
            {
                boostBarFillImage.fillAmount = 1f;
            }
        }
    }

    void HandleBoost()
    {
        if (Input.GetKeyDown(KeyCode.Space) && !_isBoosting && _cooldownTimer <= 0)
        {
            StartBoost();
        }

        if (_isBoosting)
        {
            _boostTimer -= Time.deltaTime;
            if (_boostTimer <= 0)
            {
                EndBoost();
            }
        }
        else if (_cooldownTimer > 0)
        {
            _cooldownTimer -= Time.deltaTime;
        }
    }

    // UPDATED
    void StartBoost()
    {
        _isBoosting = true;
        _baseMovementSpeed = moveSpeed * boostSpeedMultiplier; 
        _boostTimer = boostDuration;
        
        SoundManager.Instance.PlaySound("Skid"); // Play skid sound on boost activation
        
        Debug.Log("Boost activated!");
    }

    void EndBoost()
    {
        _isBoosting = false;
        _baseMovementSpeed = moveSpeed; 
        _cooldownTimer = boostCooldown;
        Debug.Log("Boost ended. Cooldown active.");
        if (_isSlowed) 
        {
            _currentSpeedMultiplier = slowdownFactor; 
        }
    }

    public void StartInvincibility()
    {
        if (_isInvincible) return;

        _isInvincible = true;
        _invincibilityTimer = invincibilityDuration;
    }

    void EndInvincibility()
    {
        _isInvincible = false;
        SetPlayerVisibility(true);
    }

    // Helper method to set player's sprite
    void SetPlayerSprite(Sprite sprite)
    {
        if (_spriteRenderer != null && sprite != null)
        {
            _spriteRenderer.sprite = sprite;
        }
    }

    void SetPlayerVisibility(bool visible)
    {
        if (_spriteRenderer != null)
        {
            _spriteRenderer.enabled = visible;
        }
    }
    
    public void ApplySlowdownEffect()
    {
        if (_isSlowed) return;

        _isSlowed = true;
        _slowdownTimer = slowdownDuration;
        _currentSpeedMultiplier = slowdownFactor; 
        SetPlayerSprite(oiledPlayerSprite); 
        Debug.Log("Player slowed down!");
    }

    void EndSlowdown()
    {
        _isSlowed = false;
        _currentSpeedMultiplier = 1f;
        SetPlayerSprite(originalPlayerSprite); 
        Debug.Log("Player speed restored!");
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("TrafficCar"))
        {
            if (!_isInvincible)
            {
                SoundManager.Instance.PlaySound("Crash");
                Debug.Log("Player collided with Traffic Car and took damage!");
                if (_gameManager != null)
                {
                    _gameManager.LoseLife();
                }
            }
        }
        else if (other.CompareTag("CatCar")) 
        {
            SoundManager.Instance.PlaySound("Splat");
            ApplySlowdownEffect();
        }
        else if (other.CompareTag("Collectible"))
        {
            SoundManager.Instance.PlaySound("Collect");

            if (other.gameObject.name.Contains("Heart")) 
            {
                Debug.Log("Player collected a heart!");
                if (_gameManager != null)
                {
                    _gameManager.RestoreLife();
                }
            }
            else if (other.gameObject.name.Contains("Coin")) 
            {
                Debug.Log("Player collected a coin!");
                if (_gameManager != null)
                {
                    _gameManager.AddTokens(1); 
                }
            }
            Destroy(other.gameObject); 
        }
    }
}