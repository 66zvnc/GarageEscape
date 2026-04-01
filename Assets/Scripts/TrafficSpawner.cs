using UnityEngine;

public class TrafficSpawner : MonoBehaviour
{
    public GameObject[] trafficCarPrefabs; 
    
    public GameObject trainPrefab; 
    [Range(0f, 1f)] 
    public float trainSpawnChance = 0.1f; 
    
    public GameObject oilSplashPrefab; 
    [Range(0f, 1f)]
    public float oilSplashSpawnChance = 0.05f; 
    public float trainScoreThreshold = 50f;
    public float oilSplashScoreThreshold = 70f; 

    public float minX = -2f; 
    public float maxX = 2f; 
    public float spawnY = 6f;

    public GameObject heartCollectiblePrefab; 
    [Range(0f, 1f)]
    public float collectibleSpawnChance = 0.01f; 

    public GameObject coinCollectiblePrefab; 
    [Range(0f, 1f)]
    public float coinSpawnChance = 0.005f; 

    private float _timer;
    private GameManager _gameManager; 
    private PlayerController _playerController; 
    private float _trainMinXBound; 
    private float _trainMaxXBound; 

    // Corner Penalty Variables
    public float cornerStayPenaltyDuration = 1.5f; 
    public float cornerPenaltySpawnInterval = 0.2f; 
    public float cornerPenaltySpawnWidth = 1.0f; 

    private enum CornerPenaltySide { None, Left, Right }
    private CornerPenaltySide _currentPenaltySide = CornerPenaltySide.None;
    private bool _isCornerPenaltyActive = false;
    private float _cornerPenaltySpawnTimer = 0f;

    void Start()
    {
        _gameManager = FindObjectOfType<GameManager>();
        if (_gameManager == null)
        {
            Debug.LogError("TrafficSpawner: GameManager not found in the scene! Make sure an object with GameManager script exists.");
        } 
        else 
        {
            _timer = _gameManager.CurrentSpawnInterval; 
        }

        _playerController = FindObjectOfType<PlayerController>(); 
        if (_playerController == null)
        {
            Debug.LogError("TrafficSpawner: PlayerController not found in the scene! Cannot implement corner penalty.");
        }
        
        if (trafficCarPrefabs == null || trafficCarPrefabs.Length == 0)
        {
            Debug.LogWarning("TrafficSpawner: No regular traffic car prefabs assigned! Please assign them in the Inspector under 'Traffic Car Prefabs'.");
        }

        if (trainPrefab == null)
        {
            Debug.LogWarning("TrafficSpawner: Train Prefab is not assigned. Train will never spawn.");
        }
        else 
        {
            float cameraHalfWidth = Camera.main.orthographicSize * Camera.main.aspect;
            SpriteRenderer trainSpriteRenderer = trainPrefab.GetComponent<SpriteRenderer>();
            if (trainSpriteRenderer != null)
            {
                float trainHalfWidth = trainSpriteRenderer.bounds.size.x / 2f;
                _trainMinXBound = -cameraHalfWidth + trainHalfWidth;
                _trainMaxXBound = cameraHalfWidth - trainHalfWidth;
            }
            else
            {
                Debug.LogWarning("TrafficSpawner: Train Prefab does not have a SpriteRenderer component. Cannot calculate accurate train spawn bounds.");
            }
        }

        if (oilSplashPrefab == null) 
        {
            Debug.LogWarning("TrafficSpawner: Oil Splash Prefab is not assigned. Oil splashes will never spawn.");
        }

        if (heartCollectiblePrefab == null)
        {
            Debug.LogWarning("TrafficSpawner: Heart Collectible Prefab is not assigned. Heart collectibles will never spawn.");
        }

        if (coinCollectiblePrefab == null)
        {
            Debug.LogWarning("TrafficSpawner: Coin Collectible Prefab is not assigned. Coin collectibles will never spawn.");
        }
    }

    void Update()
    {
        if (_gameManager != null && _gameManager.IsGamePlaying)
        {
            _timer -= Time.deltaTime; 
            if (_timer <= 0) 
            {
                SpawnTrafficCarOrCollectible(); 
                _timer = _gameManager.CurrentSpawnInterval;
            }

            if (_playerController != null)
            {
                if (_gameManager != null && _gameManager.IsGamePlaying)
                {
                    if (_playerController.LeftCornerStayTime >= cornerStayPenaltyDuration && _currentPenaltySide != CornerPenaltySide.Left)
                    {
                        ActivateCornerPenalty(CornerPenaltySide.Left);
                    }
                    else if (_playerController.RightCornerStayTime >= cornerStayPenaltyDuration && _currentPenaltySide != CornerPenaltySide.Right)
                    {
                        ActivateCornerPenalty(CornerPenaltySide.Right);
                    }
                    else if (_isCornerPenaltyActive && _playerController.LeftCornerStayTime < cornerStayPenaltyDuration && _playerController.RightCornerStayTime < cornerStayPenaltyDuration)
                    {
                        DeactivateCornerPenalty();
                    }
                } else if (_isCornerPenaltyActive) {
                    DeactivateCornerPenalty();
                }

                if (_isCornerPenaltyActive)
                {
                    _cornerPenaltySpawnTimer -= Time.deltaTime;
                    if (_cornerPenaltySpawnTimer <= 0)
                    {
                        SpawnPenaltyCar(_currentPenaltySide);
                        _cornerPenaltySpawnTimer = cornerPenaltySpawnInterval;
                    }
                }
            }
        } else if (_isCornerPenaltyActive) {
            DeactivateCornerPenalty();
        }
    }

    void SpawnTrafficCarOrCollectible()
    {
        if ((trafficCarPrefabs == null || trafficCarPrefabs.Length == 0) && trainPrefab == null && oilSplashPrefab == null && heartCollectiblePrefab == null && coinCollectiblePrefab == null)
        {
            Debug.LogWarning("TrafficSpawner: Cannot spawn anything, no car, train, oil splash, or collectibles assigned!");
            return;
        }

        GameObject objectToSpawn = null;
        float finalSpawnX;

        if (coinCollectiblePrefab != null && Random.value < coinSpawnChance)
        {
            SpawnCollectible(coinCollectiblePrefab);
            return;
        }
        else if (heartCollectiblePrefab != null && Random.value < collectibleSpawnChance)
        {
            SpawnCollectible(heartCollectiblePrefab);
            return;
        }
        else if (_gameManager != null && _gameManager.Score >= oilSplashScoreThreshold && Random.value < oilSplashSpawnChance && oilSplashPrefab != null)
        {
            objectToSpawn = oilSplashPrefab;
            finalSpawnX = Random.Range(minX, maxX); 
            Debug.Log("Spawning Oil Splash!");
        }
        else if (_gameManager != null && _gameManager.Score >= trainScoreThreshold && Random.value < trainSpawnChance && trainPrefab != null)
        {
            objectToSpawn = trainPrefab;
            finalSpawnX = Random.Range(_trainMinXBound, _trainMaxXBound); 
            Debug.Log("Spawning Train!");
            SoundManager.Instance.PlaySound("TrainHorn"); // NEW: Play the train horn sound
        }
        else 
        {
            if (trafficCarPrefabs != null && trafficCarPrefabs.Length > 0)
            {
                int randomIndex = Random.Range(0, trafficCarPrefabs.Length);
                objectToSpawn = trafficCarPrefabs[randomIndex];
                finalSpawnX = Random.Range(minX, maxX); 
            }
            else if (trainPrefab != null) 
            {
                objectToSpawn = trainPrefab;
                finalSpawnX = Random.Range(_trainMinXBound, _trainMaxXBound); 
                Debug.LogWarning("TrafficSpawner: No regular car prefabs assigned. Spawning train as fallback.");
            }
            else if (oilSplashPrefab != null) 
            {
                objectToSpawn = oilSplashPrefab;
                finalSpawnX = Random.Range(minX, maxX);
                Debug.LogWarning("TrafficSpawner: No regular car/train prefabs assigned. Spawning oil splash as fallback.");
            }
            else if (heartCollectiblePrefab != null) 
            {
                SpawnCollectible(heartCollectiblePrefab);
                return;
            }
            else if (coinCollectiblePrefab != null) 
            {
                SpawnCollectible(coinCollectiblePrefab);
                return;
            }
            else 
            {
                Debug.LogWarning("TrafficSpawner: No traffic or collectible objects to spawn!");
                return;
            }
        }
        
        if (objectToSpawn != null)
        {
            Vector2 spawnPosition = new Vector2(finalSpawnX, spawnY); 
            GameObject newTrafficObject = Instantiate(objectToSpawn, spawnPosition, Quaternion.identity);

            TrafficCar trafficCarScript = newTrafficObject.GetComponent<TrafficCar>();
            if (trafficCarScript != null && _gameManager != null)
            {
                trafficCarScript.moveSpeed = _gameManager.CurrentTrafficSpeed;
            }
            else
            {
                Debug.LogWarning("TrafficSpawner: TrafficCar script not found on spawned object or GameManager not found.");
            }
        }
    }

    void SpawnCollectible(GameObject collectiblePrefab)
    {
        if (collectiblePrefab == null) return;

        float randomX = Random.Range(minX, maxX);
        Vector2 spawnPosition = new Vector2(randomX, spawnY);
        GameObject newCollectible = Instantiate(collectiblePrefab, spawnPosition, Quaternion.identity);
        Debug.Log("Spawning Collectible: " + collectiblePrefab.name); 
    }

    private void SpawnPenaltyCar(CornerPenaltySide side)
    {
        if (trafficCarPrefabs == null || trafficCarPrefabs.Length == 0)
        {
            Debug.LogWarning("TrafficSpawner: No regular traffic car prefabs to spawn for corner penalty!");
            return;
        }

        float penaltyX;
        float cameraHalfWidth = Camera.main.orthographicSize * Camera.main.aspect;

        if (side == CornerPenaltySide.Left)
        {
            penaltyX = Random.Range(-cameraHalfWidth, -cameraHalfWidth + cornerPenaltySpawnWidth);
        }
        else 
        {
            penaltyX = Random.Range(cameraHalfWidth - cornerPenaltySpawnWidth, cameraHalfWidth);
        }

        int randomIndex = Random.Range(0, trafficCarPrefabs.Length);
        GameObject objectToSpawn = trafficCarPrefabs[randomIndex];

        Vector2 spawnPosition = new Vector2(penaltyX, spawnY); 
        GameObject newTrafficObject = Instantiate(objectToSpawn, spawnPosition, Quaternion.identity);

        TrafficCar trafficCarScript = newTrafficObject.GetComponent<TrafficCar>();
        if (trafficCarScript != null && _gameManager != null)
        {
            trafficCarScript.moveSpeed = _gameManager.CurrentTrafficSpeed;
        }
        else
        {
            Debug.LogWarning("TrafficSpawner: TrafficCar script not found on penalty spawned object or GameManager not found.");
        }
        Debug.Log($"Spawning penalty car on {side} side at X={penaltyX}");
    }

    private void ActivateCornerPenalty(CornerPenaltySide side)
    {
        _isCornerPenaltyActive = true;
        _currentPenaltySide = side;
        _cornerPenaltySpawnTimer = 0f; 
        Debug.Log($"Corner penalty activated for {side} side!");

        // Trigger camera shake and earthquake sound
        if (CameraShake.Instance != null)
        {
            CameraShake.Instance.StartShake();
        }
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySound("Earthquake"); 
        }
    }

    private void DeactivateCornerPenalty()
    {
        _isCornerPenaltyActive = false;
        _currentPenaltySide = CornerPenaltySide.None;
        _cornerPenaltySpawnTimer = 0f; 
        Debug.Log("Corner penalty deactivated.");
    }
}