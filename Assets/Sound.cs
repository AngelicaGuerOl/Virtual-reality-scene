using UnityEngine;
using UnityEngine.Video;

public class Sound : MonoBehaviour
{
    [Header("Referencias")]
    public AudioSource audioSource;        // Arrastra aquí el AudioSource
    public Renderer indicatorRenderer;     // Arrastra el objeto Indicator_Light aquí
    public VideoPlayer videoPlayer;        // 🎬 Arrastra aquí el VideoPlayer del televisor

    [Header("Materiales")]
    public Material activeMaterial;        // Material rojo (activo)
    private Material originalMaterial;     // Guardará el material original automáticamente

    void Start()
    {
        // Guarda el material original al iniciar
        if (indicatorRenderer != null)
        {
            originalMaterial = indicatorRenderer.material;
        }
        else
        {
            Debug.LogError("⚠️ No se asignó el Renderer del indicador.");
        }

        // Verifica el AudioSource
        if (audioSource == null)
        {
            Debug.LogWarning("🎧 No se asignó un AudioSource, solo se usará la luz y el video.");
        }

        // Verifica el VideoPlayer
        if (videoPlayer == null)
        {
            Debug.LogWarning("📺 No se asignó un VideoPlayer. El televisor no se controlará.");
        }
        else
        {
            videoPlayer.playOnAwake = false; // Evita que se reproduzca al inicio
        }
    }

    void Update()
    {
        // Cuando presionas ESPACIO
        if (Input.GetKeyDown(KeyCode.Space))
        {
            // 🔊 Reproducir sonido
            if (audioSource != null && audioSource.clip != null)
            {
                audioSource.Play();
                Debug.Log("🎵 Reproduciendo sonido...");
            }

            // 💡 Cambiar luz a rojo
            if (indicatorRenderer != null && activeMaterial != null)
            {
                indicatorRenderer.material = activeMaterial;
                Debug.Log("🔴 Luz activada (rojo)");
            }

            // 🎬 Reproducir o pausar el video
            if (videoPlayer != null)
            {
                if (videoPlayer.isPlaying)
                {
                    videoPlayer.Pause();
                    Debug.Log("⏸️ Video pausado");
                }
                else
                {
                    videoPlayer.Play();
                    Debug.Log("▶️ Video reproduciéndose");
                }
            }
        }

        // Cuando sueltas ESPACIO
        if (Input.GetKeyUp(KeyCode.Space))
        {
            // 🔇 Detener sonido (opcional)
            if (audioSource != null && audioSource.isPlaying)
            {
                audioSource.Stop();
                Debug.Log("🔇 Sonido detenido");
            }

            // ⚪ Restaurar el material original
            if (indicatorRenderer != null && originalMaterial != null)
            {
                indicatorRenderer.material = originalMaterial;
                Debug.Log("⚪ Luz desactivada (original)");
            }
        }
    }
}
