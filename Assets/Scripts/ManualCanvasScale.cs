using UnityEngine;

[RequireComponent(typeof(Canvas))]
public class ManualCanvasScale : MonoBehaviour
{
    public Vector2 referenceResolution = new Vector2(1920f, 1080f);

    void Update()
    {
        Canvas canvas = GetComponent<Canvas>();
        float scaleW = Screen.width / referenceResolution.x;
        float scaleH = Screen.height / referenceResolution.y;
        canvas.scaleFactor = Mathf.Sqrt(scaleW * scaleH); // entspricht Match 0.5
    }
}