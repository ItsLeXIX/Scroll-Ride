using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    public AudioClip buttonHoverSound;
    private AudioSource buttonAudio;
    [Header("Audio")]
    public AudioClip[] menuMusic;
    private AudioSource audioSource;
    private float musicVolume = 0.5f;
    private int musicIndex = 0;

    [Header("Backgrounds")]
    public Image backgroundImage;
    public Sprite[] backgrounds;

    private int currentIndex = 0;

    void Start()
    {
        if (menuMusic.Length > 0)
        {

            audioSource = gameObject.AddComponent<AudioSource>();
            buttonAudio = gameObject.AddComponent<AudioSource>();
            musicIndex = Random.Range(0, menuMusic.Length);
            audioSource.clip = menuMusic[musicIndex];
            audioSource.loop = true;
            audioSource.volume = musicVolume;
            audioSource.Play();
        }

        if (backgrounds.Length == 0) return;

        currentIndex = Random.Range(0, backgrounds.Length);
        SetBackground(currentIndex);
    }

    public void NextBackground()
    {
        if (backgrounds.Length == 0) return;

        currentIndex = (currentIndex + 1) % backgrounds.Length;


        musicIndex++;
        if (musicIndex >= menuMusic.Length)
        {
            musicIndex = 0;
        }
        audioSource.clip = menuMusic[musicIndex];
        audioSource.Play();
        SetBackground(currentIndex);

      
    }
    public void HoverButtonSoun()
    {
        buttonAudio.clip = buttonHoverSound;
        buttonAudio.volume = 1f;
        buttonAudio.Play();
    }

    private void SetBackground(int index)
    {
        if (backgroundImage != null)
            backgroundImage.sprite = backgrounds[index];
    }
    public void StartGame()
    {
        SceneManager.LoadScene("MainGame");
    }

    public void ExitGame()
    {
    #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
    #else
        Application.Quit();
    #endif
    }
}
