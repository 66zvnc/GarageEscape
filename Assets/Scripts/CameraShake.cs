using UnityEngine;
using System.Collections;

public class CameraShake : MonoBehaviour
{
    // Singleton instance to easily access this script from anywhere
    public static CameraShake Instance { get; private set; }

    public Camera cameraToShake; // Drag your Main Camera here in the Inspector
    public float shakeDuration = 0.2f; // How long the shake lasts
    public float shakeMagnitude = 0.05f; // How much the camera moves during shake

    private Vector3 _originalCameraPosition;
    private Coroutine _currentShakeCoroutine; // To stop existing shakes if a new one starts

    void Awake()
    {
        // Implement the singleton pattern
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject); // Destroy duplicate instances
        }
        else
        {
            Instance = this;
            // Don't destroy this object when loading new scenes if you want camera shake to persist
            // DontDestroyOnLoad(gameObject);
        }

        if (cameraToShake == null)
        {
            cameraToShake = Camera.main; // Try to find the main camera if not assigned
            if (cameraToShake == null)
            {
                Debug.LogError("CameraShake: No camera assigned and Main Camera not found!");
            }
        }
    }

    void Start()
    {
        if (cameraToShake != null)
        {
            _originalCameraPosition = cameraToShake.transform.localPosition;
        }
    }

    // Public method to start the shake effect
    public void StartShake()
    {
        if (cameraToShake == null) return;

        if (_currentShakeCoroutine != null)
        {
            StopCoroutine(_currentShakeCoroutine); // Stop any ongoing shake
            cameraToShake.transform.localPosition = _originalCameraPosition; // Reset camera position
        }
        _currentShakeCoroutine = StartCoroutine(ShakeCoroutine());
    }

    // Coroutine to perform the shake animation
    private IEnumerator ShakeCoroutine()
    {
        float timer = 0f;
        // Use WaitForEndOfFrame to ensure camera moves after all other updates
        // Or WaitForSeconds, but if Time.timeScale is 0, it won't run.
        // Since we are not pausing for this effect, Time.deltaTime is fine.

        while (timer < shakeDuration)
        {
            // Get a random offset within the shake magnitude
            float offsetX = Random.Range(-1f, 1f) * shakeMagnitude;
            float offsetY = Random.Range(-1f, 1f) * shakeMagnitude;

            // Apply the offset to the camera's local position
            // Keep Z constant for 2D games
            cameraToShake.transform.localPosition = _originalCameraPosition + new Vector3(offsetX, offsetY, 0f);

            timer += Time.deltaTime;
            yield return null; // Wait for the next frame
        }

        // Ensure camera returns to its original position after shaking
        cameraToShake.transform.localPosition = _originalCameraPosition;
        _currentShakeCoroutine = null;
    }
}