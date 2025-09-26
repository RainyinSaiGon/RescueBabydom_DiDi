using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI; 


/// A persistent singleton class for managing all audio in the game.
/// It handles background music and automatically assigns sounds to UI elements.
public class SoundManager : MonoBehaviour
{
    // The static instance of the SoundManager to ensure only one exists.
    public static SoundManager Instance;

    [Header("Audio Sources")]
    [Tooltip("The AudioSource for playing background music.")]
    [SerializeField] private AudioSource musicSource;
    [Tooltip("The AudioSource for playing sound effects.")]
    [SerializeField] private AudioSource effectsSource;

    [Header("Default Audio Clips")]
    [Tooltip("The default background music for the game.")]
    public AudioClip backgroundMusic;
    [Tooltip("The default sound effect for UI interactions (buttons, sliders, etc.).")]
    public AudioClip defaultUISound;

    public bool IsMusicPlaying => musicSource.isPlaying;

    // Private variable to track the state of sound effects. Defaults to true (on).
    private bool areSoundEffectsEnabled = true;

    // Public property for other scripts to check the SFX state.
    public bool IsSoundEnabled => areSoundEffectsEnabled;

    /// Awake is called when the script instance is being loaded.
    void Awake()
    {
        // Implement the singleton pattern.
        if (Instance == null)
        {
            // If this is the first instance, set it to this object.
            Instance = this;
            // Mark this GameObject to not be destroyed when loading new scenes.
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            // If an instance already exists, destroy this new one.
            Destroy(gameObject);
            return;
        }

        // Start playing the background music if it's assigned.
        if (backgroundMusic != null)
        {
            musicSource.clip = backgroundMusic;
            musicSource.loop = true;
            musicSource.Play();
        }
    }

    /// This function is called when the object becomes enabled and active.
    private void OnEnable()
    {
        // Subscribe the AssignSoundToAllUIElements method to the sceneLoaded event.
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    /// This function is called when the behaviour becomes disabled.
    private void OnDisable()
    {
        // Unsubscribe from the event to prevent memory leaks.
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    /// Method that gets called every time a new scene is finished loading.
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Automatically find and assign sounds to all UI elements in the new scene.
        AssignSoundToAllUIElements();
    }

    /// Plays a single sound effect clip one time.
    public void PlaySound(AudioClip clip)
    {
        // --- MODIFIED ---
        // Check if SFX are enabled before playing.
        if (areSoundEffectsEnabled && clip != null)
        {
            effectsSource.PlayOneShot(clip);
        }
        // --- END MODIFICATION ---
    }

    public void DisableSound()
    {
        areSoundEffectsEnabled = false;
    }

    /// <summary>
    /// Enables sound effects to be played.
    /// </summary>
    public void EnableSound()
    {
        areSoundEffectsEnabled = true;
    }

    /// Plays the default UI sound. This is useful for direct assignment in the Inspector.
    public void PlayDefaultUISound()
    {
        PlaySound(defaultUISound);
    }

    // ---- Private Handler Methods for UI Events ----
    /// Handler for Slider's onValueChanged event. It ignores the float value and plays the sound.
    private void HandleSliderValueChanged(float value)
    {
        PlayDefaultUISound();
    }

    /// Handler for Toggle's onValueChanged event. It ignores the boolean value and plays the sound.
    private void HandleToggleValueChanged(bool isOn)
    {
        PlayDefaultUISound();
    }

    public void StopMusic()
    {
        if (musicSource.isPlaying)
        {
            musicSource.Stop();
        }
    }

    /// Starts or resumes the background music.
    public void StartMusic()
    {
        if (!musicSource.isPlaying)
        {
            musicSource.Play();
        }
    }


    /// Finds all interactive UI elements in the scene and assigns the default UI sound to them.
    private void AssignSoundToAllUIElements()
    {
        // --- Find and assign sound to all Buttons ---
        Button[] buttons = Resources.FindObjectsOfTypeAll<Button>();
        foreach (Button button in buttons)
        {
            if (button.gameObject.scene.name == null) continue; // Skip prefabs
            button.onClick.RemoveListener(PlayDefaultUISound);
            button.onClick.AddListener(PlayDefaultUISound);
        }

        // --- Find and assign sound to all Sliders ---
        Slider[] sliders = Resources.FindObjectsOfTypeAll<Slider>();
        foreach (Slider slider in sliders)
        {
            if (slider.gameObject.scene.name == null) continue; // Skip prefabs
            slider.onValueChanged.RemoveListener(HandleSliderValueChanged);
            slider.onValueChanged.AddListener(HandleSliderValueChanged);
        }

        // --- Find and assign sound to all Toggles ---
        Toggle[] toggles = Resources.FindObjectsOfTypeAll<Toggle>();
        foreach (Toggle toggle in toggles)
        {
            if (toggle.gameObject.scene.name == null) continue; // Skip prefabs
            toggle.onValueChanged.RemoveListener(HandleToggleValueChanged);
            toggle.onValueChanged.AddListener(HandleToggleValueChanged);
        }
    }
}