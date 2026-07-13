using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Rendering.Universal;
using System.Collections;
using UnityEngine.Video;

public class GameController : MonoBehaviour
{
    [Header("Checkpoint Splash")]
    public SpriteRenderer splashArt; 
    public float splashDuration = 20f;

    [Header("Act 2")]
    public Light2D globalLight;
    public AudioSource musicSource;
    public AudioClip act2Music;
    public AudioClip act2Music2;
    public AudioClip act2Music3;
    public AudioClip act3Music;
    public ParticleSystem rainParticles;
    public AudioSource thunderSource;
    public AudioClip[] thunderSounds;
    public SpriteRenderer splashArt2;
    public SpriteRenderer backgroundScene;
    public Sprite background2;
    public GameObject act1;
    public GameObject act2;
    public Transform player;
    public Player playerBools;
    public Transform act2TeleportPoint;
    public ChangeCinemachineCollider colliderChanger;
    public Canvas canvas;
    public VideoPlayer videoPlayer;
    public GameObject water;
    public GameObject waterColliders;
    public GameObject obnoxiousBubble;

    private bool thunderActive = false;
    public float lowerPerSec = 5f;
    public float disableHeight = -90f;

    private bool act2Started = false;
    public float currentAct = 1f;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (rainParticles != null)
            rainParticles.Stop();

        act1.SetActive(true);
        act2.SetActive(false);
        currentAct = 1f;

        colliderChanger.SwitchToAct1();

        Application.targetFrameRate = 60;
        QualitySettings.vSyncCount = 1;
        videoPlayer.audioOutputMode = VideoAudioOutputMode.None;
    }

    // Update is called once per frame
    void Update()
    {
        #if UNITY_EDITOR
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            TeleportPlayerToAct2();
        }
        #endif
    }

    public void ShowCheckpointSplash(Sprite sprite)
    {
        splashArt.sprite = sprite;
        splashArt.enabled = true;
        CancelInvoke(nameof(HideSplash));
        Invoke(nameof(HideSplash), splashDuration);
    }

    public void ShowAct2Splash(Sprite sprite)
    {
        splashArt2.sprite = sprite;
        splashArt2.enabled = true;
        CancelInvoke(nameof(HideSplashAct2));
        Invoke(nameof(HideSplashAct2), splashDuration);
    }

    private void HideSplash()
    {
        splashArt.enabled = false;
    }

    private void HideSplashAct2()
    {  
        splashArt2.enabled = false;
    }
    
    public void StartAct2()
    {
        if (act2Started) return;
        act2Started = true;
        currentAct = 2f;

        if (backgroundScene != null && background2 != null) {
            backgroundScene.sprite = background2;
        }

        act1.SetActive(false);
        act2.SetActive(true);

        colliderChanger.SwitchToAct2();

        if (globalLight != null)
            StartCoroutine(FadeLight(globalLight, 0.6f, 3f));

        if (musicSource != null && act2Music != null)
        {
            musicSource.Stop();
            musicSource.clip = act2Music;
            musicSource.Play();
        }

        if (rainParticles != null)
            rainParticles.Play();

        thunderActive = true;
        Invoke(nameof(PlayRandomThunder), Random.Range(5f, 10f));

        StartCoroutine(PlayCutsceneAct2());

        // ShowAct2Splash(splashArt2.sprite);
    }

    private IEnumerator FadeLight(Light2D light, float targetIntensity, float duration)
    {
        float startIntensity = light.intensity;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            light.intensity = Mathf.Lerp(startIntensity, targetIntensity, elapsed / duration);
            yield return null;
        }

        light.intensity = targetIntensity; // ensure final value
    }

    private void PlayRandomThunder()
    {
        if (!thunderActive)
            return;

        if (thunderSource != null && thunderSounds.Length > 0)
        {
            AudioClip clip = thunderSounds[Random.Range(0, thunderSounds.Length)];
                thunderSource.PlayOneShot(clip);
        }

        Invoke(nameof(PlayRandomThunder), Random.Range(20f, 40f));
    }

    public void TeleportPlayerToAct2()
    {
        if (player == null || act2TeleportPoint == null)
            return;

        player.position = act2TeleportPoint.position;

        Debug.Log("Debug Teleport: Player moved to Act 2 start.");
    }

    public void MusicTransitionAct2()
    {
        if (musicSource != null && act2Music2 != null)
        {
            musicSource.Stop();
            musicSource.clip = act2Music2;
            musicSource.volume = 0.7f * musicSource.volume;
            musicSource.Play();
        }
    }

    private IEnumerator PlayCutsceneAct2()
    {
        if (canvas == null || videoPlayer == null)
            yield break;

        playerBools.controlEnabled = false;
        canvas.gameObject.SetActive(true);

    #if UNITY_WEBGL
        videoPlayer.url = Application.streamingAssetsPath + "/cutscene.mp4";
    #else
        videoPlayer.url = System.IO.Path.Combine(Application.streamingAssetsPath, "cutscene.mp4");
    #endif
        videoPlayer.Prepare();

        float timer = 0f;
        while (!videoPlayer.isPrepared && timer < 5f)
        {
            timer += Time.deltaTime;
            yield return null;
        }
        if (!videoPlayer.isPrepared)
        {
            Debug.LogError("Video failed to prepare!");
            canvas.gameObject.SetActive(false);
            playerBools.controlEnabled = true;
            yield break;
        }

        videoPlayer.Play();

        while (videoPlayer.isPlaying)
            yield return null;
        
        canvas.gameObject.SetActive(false);
        playerBools.controlEnabled = true;
    }

    public void StartAct3()
    {
        currentAct = 3f;
        // Start a Coroutine to have the Water object transform vertically down for a few seconds before disabling
        StartCoroutine(LowerWaterLevel());
        // Start a Coroutine to return the brightness back to normal
        StartCoroutine(FadeLight(globalLight, 1f, 5f));
        // Change the BGM
        MusicTransitionAct3();
        // Stop the Thunder Coroutine
        thunderActive = false;
        CancelInvoke(nameof(PlayRandomThunder));
        if (thunderSource != null)
            thunderSource.Stop();
        // Disable the Rain particle system
        if (rainParticles != null)
            rainParticles.Stop();
        ShowCheckpointSplash(splashArt.sprite);
    }

    private IEnumerator LowerWaterLevel()
    {
        if (water == null)
            yield break;

        Transform waterTransform = water.transform;
        Transform waterCollidersTransform = waterColliders.transform;
        while (waterTransform.position.y > disableHeight)
        {
            float newY = waterTransform.position.y - (lowerPerSec * Time.deltaTime);
            waterTransform.position = new Vector3(
                waterTransform.position.x,
                newY,
                waterTransform.position.z
            ); 
            waterCollidersTransform.position = new Vector3(
                waterCollidersTransform.position.x,
                newY,
                waterCollidersTransform.position.z
            );
            yield return null;
        }
        water.SetActive(false);
        waterColliders.SetActive(false);
        obnoxiousBubble.SetActive(false);
    }

    public void MusicTransitionAct3()
    {
        if (musicSource != null && act3Music != null)
        {
            musicSource.Stop();
            musicSource.clip = act3Music;
            musicSource.volume = 0.7f * musicSource.volume;
            musicSource.Play();
        }
    }
    

}
