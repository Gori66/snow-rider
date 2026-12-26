using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class TitleScreenManager : MonoBehaviour
{
    [Header("Spiel-Referenzen")]
    public PlayerController playerController;
    public MapManager mapManager;
    public ScoreManager scoreManager;

    [Header("Kamera")]
    public Transform cameraTransform;      // Main Camera (Kind des Players)
    public Transform titleCameraPoint;     // leeres Objekt, ebenfalls Kind des Players
    public float transitionDuration = 1.2f;

    [Header("UI")]
    public GameObject titlePanel;          // Panel mit "Zum Fahren klicken"
    public GameObject liveScoreObject;     // LiveScoreText (während der Fahrt)
    public GameObject sign;                // Schild mit Beste, Punkte & Gespielt
    public TextMeshProUGUI highScoreText;
    public TextMeshProUGUI lastScoreText;
    public TextMeshProUGUI playsText;

    private bool started = false;
    private float timeSinceLoad = 0f;

    void Start()
    {
        // Alles anhalten
        playerController.enabled = false;
        mapManager.isScrolling = false;
        scoreManager.enabled = false;

        // Zahlen anzeigen
        highScoreText.text = PlayerPrefs.GetInt("HighScore", 0).ToString();
        lastScoreText.text = PlayerPrefs.GetInt("LastScore", 0).ToString();
        playsText.text = PlayerPrefs.GetInt("Plays", 0).ToString();

        titlePanel.SetActive(true);
        if (liveScoreObject != null) liveScoreObject.SetActive(false);

        // Kamera auf Titel-Position setzen (beide sind Kinder des Players)
        cameraTransform.localPosition = titleCameraPoint.localPosition;
        cameraTransform.localRotation = titleCameraPoint.localRotation;
    }

    void Update()
    {
        timeSinceLoad += Time.deltaTime;
        if (started || timeSinceLoad < 0.3f) return; // kurze Sperre gegen versehentliche Klicks

        bool clicked =
            (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) ||
            (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame) ||
            (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame);

        if (clicked)
        {
            StartCoroutine(StartRun());
        }
    }

    IEnumerator StartRun()
    {
        started = true;
        titlePanel.SetActive(false);

        // Gameplay-Pose der Kamera = Pose, die sie im Editor hatte.
        // Sie steht in der Szene noch auf Titel-Position, daher merken wir sie uns vorab:
        Vector3 startPos = cameraTransform.localPosition;
        Quaternion startRot = cameraTransform.localRotation;

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / transitionDuration;
            float s = Mathf.SmoothStep(0f, 1f, t);
            cameraTransform.localPosition = Vector3.Lerp(startPos, gameplayLocalPos, s);
            cameraTransform.localRotation = Quaternion.Slerp(startRot, gameplayLocalRot, s);
            yield return null;
        }

        cameraTransform.localPosition = gameplayLocalPos;
        cameraTransform.localRotation = gameplayLocalRot;

        // Schild nach der Kamerafahrt ausblenden
        sign.SetActive(false);

        // Spiel freigeben
        if (liveScoreObject != null) liveScoreObject.SetActive(true);
        playerController.enabled = true;
        mapManager.isScrolling = true;
        scoreManager.enabled = true;
    }

    // Die Ego-Perspektive: im Inspector einstellbar
    [Header("Ego-Kamera (Ziel nach dem Klick)")]
    public Vector3 gameplayLocalPos = new Vector3(0f, 1f, 0f);
    public Vector3 gameplayLocalEuler = Vector3.zero;

    private Quaternion gameplayLocalRot => Quaternion.Euler(gameplayLocalEuler);
}