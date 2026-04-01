using UnityEngine;
using System; 

[Serializable]
public class Sound
{
    public string name; 

    public AudioClip clip; 

    [Range(0f, 1f)]
    public float volume = 1f;
    [Range(0.1f, 3f)]
    public float pitch = 1f; 

    public bool loop = false; 

    [HideInInspector]
    public AudioSource source;
}


public class SoundManager : MonoBehaviour
{
    private static SoundManager _instance;

    public static SoundManager Instance
    {
        get
        {
            // If the instance doesn't exist yet, we need to find or create it.
            if (_instance == null)
            {
                // First, try to find an existing SoundManager in the scene.
                _instance = FindObjectOfType<SoundManager>();

                // If no instance was found, we must create one.
                if (_instance == null)
                {
                    // Load the SoundManager prefab from the "Resources" folder.
                    // The path is relative to the Resources folder, and you don't need the ".prefab" extension.
                    GameObject soundManagerPrefab = Resources.Load<GameObject>("SoundManager");

                    if (soundManagerPrefab != null)
                    {
                        // Instantiate the prefab to create a new instance in the scene.
                        GameObject instanceGo = Instantiate(soundManagerPrefab);
                        _instance = instanceGo.GetComponent<SoundManager>();
                        // The Awake() method on this new instance will handle DontDestroyOnLoad.
                    }
                    else
                    {
                        Debug.LogError("SoundManager: 'SoundManager' prefab not found in a 'Resources' folder!");
                    }
                }
            }
            return _instance;
        }
    }

    public Sound[] sounds;

    void Awake()
    {
        // This is the core of the singleton pattern.
        // If an instance already exists and it's not this one, destroy this one.
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return; // Exit Awake to prevent further initialization
        }

        // Set this as the instance and make it persistent across scenes.
        _instance = this;
        DontDestroyOnLoad(gameObject);

        // Create an AudioSource for each sound in our array
        // Check if sources have already been created to prevent duplication
        foreach (Sound s in sounds)
        {
            if (s.source == null)
            {
                s.source = gameObject.AddComponent<AudioSource>();
            }
            s.source.clip = s.clip;
            s.source.volume = s.volume;
            s.source.pitch = s.pitch;
            s.source.loop = s.loop;
        }
    }

    public void PlaySound(string soundName)
    {
        // Now 'sounds' will be populated from the prefab, so it won't be null.
        Sound s = Array.Find(sounds, sound => sound.name == soundName);

        if (s == null)
        {
            Debug.LogWarning("SoundManager: Sound '" + soundName + "' not found!");
            return;
        }

        s.source.Play();
    }

    public void StopSound(string soundName)
    {
        Sound s = Array.Find(sounds, sound => sound.name == soundName);

        if (s == null)
        {
            Debug.LogWarning("SoundManager: Sound '" + soundName + "' not found!");
            return;
        }
        
        s.source.Stop();
    }
}