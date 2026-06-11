using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using UnityEngine.EventSystems;
using TMPro;                                    

/// <summary>
/// Controlador de vídeo con botones de retroceso/avance 10 s, play-pause,
/// slider para ver y cambiar la posición de reproducción
/// y un Text Mesh Pro que muestra el tiempo actual en MM:SS.
/// </summary>
[RequireComponent(typeof(VideoPlayer))]
public class VideoControllerUI : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [Header("UI References")]
    [Tooltip("Slider que muestra la posición actual del video y permite adelantar/rebobinar arrastrándolo.")]
    [SerializeField] private Slider timeSlider;

    [Tooltip("Texto (TMP) que muestra el tiempo actual en formato MM:SS.")]
    [SerializeField] private TMP_Text timeText;     

    private VideoPlayer videoPlayer;
    private bool userIsDragging;

    private void Awake()
    {
        videoPlayer = GetComponent<VideoPlayer>();
        videoPlayer.playOnAwake = false;

        if (timeSlider != null)
        {
            timeSlider.minValue = 0f;
            timeSlider.wholeNumbers = false;
            timeSlider.onValueChanged.AddListener(OnSliderValueChanged);
        }

        if (timeText != null)                       
            timeText.text = "00:00";
    }

    private void Start()
    {
        // Si el clip ya está asignado obtenemos su duración;
        // si proviene de URL, lo hacemos cuando esté preparado.
        if (videoPlayer.clip != null)
        {
            timeSlider.maxValue = (float)videoPlayer.clip.length;
        }
        else
        {
            videoPlayer.prepareCompleted += vp =>
            {
                timeSlider.maxValue = (float)vp.length;
            };
        }

        videoPlayer.Prepare();
    }

    private void Update()
    {
        if (!videoPlayer.isPrepared) return;

        // Actualiza slider y texto mientras el usuario no esté arrastrando.
        if (!userIsDragging)
            timeSlider.value = (float)videoPlayer.time;

        UpdateTimeLabel(videoPlayer.time);          // ← NUEVO
    }

    // ---------------------------------------------------------------------
    // Métodos públicos para los botones UI
    // ---------------------------------------------------------------------

    /// <summary>Rebobina 10 segundos.</summary>
    public void Rewind10() => SeekRelative(-10f);

    /// <summary>Adelanta 10 segundos.</summary>
    public void Forward10() => SeekRelative(10f);

    /// <summary>Pausa o reanuda la reproducción.</summary>
    public void TogglePlayPause()
    {
        if (videoPlayer.isPlaying) videoPlayer.Pause();
        else videoPlayer.Play();
    }

    // ---------------------------------------------------------------------
    // Slider interaction
    // ---------------------------------------------------------------------

    private void OnSliderValueChanged(float sliderValue)
    {
        if (userIsDragging && videoPlayer.isPrepared)
        {
            videoPlayer.time = sliderValue;
            UpdateTimeLabel(sliderValue);           
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData.pointerPress == timeSlider.gameObject)
            userIsDragging = true;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (userIsDragging)
        {
            videoPlayer.time = timeSlider.value;
            userIsDragging = false;
        }
    }

    // ---------------------------------------------------------------------
    // Helpers
    // ---------------------------------------------------------------------

    private void SeekRelative(float seconds)
    {
        if (!videoPlayer.isPrepared) return;

        double target = videoPlayer.time + seconds;
        target = System.Math.Max(0, System.Math.Min(target, videoPlayer.length));
        videoPlayer.time = target;
    }

    /// <summary>Actualiza el texto con la marca de tiempo en MM:SS.</summary>
    private void UpdateTimeLabel(double timeSeconds)          // ← NUEVO
    {
        if (timeText == null) return;

        int minutes = Mathf.FloorToInt((float)(timeSeconds / 60));
        int seconds = Mathf.FloorToInt((float)(timeSeconds % 60));
        timeText.text = $"{minutes:00}:{seconds:00}";
    }
}
