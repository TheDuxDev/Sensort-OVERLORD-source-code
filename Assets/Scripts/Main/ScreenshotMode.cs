using System.Collections;
using UnityEngine;
using UnityEditor;
using System.IO;
using UnityEngine.InputSystem;
[RequireComponent(typeof(Camera))]
public class ScreenshotMode : MonoBehaviour
{
    [Header("Image settings")]
    [SerializeField][Tooltip("Factor by which you will increase the screenshot resolution.")] int enlarge = 1;
    [SerializeField] int resWidth = 1920, resHeight = 1080;
    [SerializeField] [Tooltip("Makes the background (skybox or solid color) transparent. !For URP need solid color with no alpha as background and disable post processing!")] bool transparent = false;

    [Header("Camera Settings")]
    [SerializeField] float turnSpeed = 1.0f;
    [SerializeField] float panSpeed = 1.0f;
    [SerializeField] float zoomSpeed = 1.0f;
    [SerializeField][Range(0, 1)] float slowmotionTimeScale = 0.3f;
    [SerializeField] [Range(0, 30)] int framesToAdvance = 2;

    private Vector3 mouseOrigin;
    private bool isPanning;
    private bool isRotating;
    private bool isZooming;

    public MonoBehaviour[] cameraScriptToDisable;

    float originalTimeScale;

    Vector3 originalCameraPos;
    Quaternion originalCameraRotation;
    Transform originalParent;
    private TextureFormat transp = TextureFormat.ARGB32;
    private TextureFormat nonTransp = TextureFormat.RGB24;

    public Key takeScreenshot = Key.F9;
    public Key screenshotModeKey = Key.F10;
    public Key nextFrameKey = Key.F11;
    public Key slowmotionModeKey = Key.F12;

    CameraMode currentCameraMode;
    Camera cam;

    private void Start()
    {
        originalTimeScale = Time.timeScale;
        if (GetComponent<Camera>() != null)
            cam = GetComponent<Camera>();
        else
            Debug.LogError("ScreenshotMode.cs could not find a Camera component! Make sure to attach it to your camera.");
    }

    private void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        if (keyboard[takeScreenshot].wasPressedThisFrame)
            TakeScreenshot();

        if (keyboard[screenshotModeKey].wasPressedThisFrame)
            ChangeCameraMode(CameraMode.photo);

        if (keyboard[slowmotionModeKey].wasPressedThisFrame)
            ChangeCameraMode(CameraMode.slowmotion);

        if (keyboard[nextFrameKey].wasPressedThisFrame && currentCameraMode == CameraMode.photo)
            StartCoroutine(AdvanceFrames());

        if (currentCameraMode != CameraMode.normal)
            TickMode();
    }

    void ChangeCameraMode(CameraMode mode)
    {
        if (currentCameraMode == mode)
        {
            Time.timeScale = originalTimeScale;
            currentCameraMode = CameraMode.normal;
            transform.localPosition = originalCameraPos;
            transform.localRotation = originalCameraRotation;
            transform.SetParent(originalParent);
            ToggleScripts(true);
            return;
        }

        originalCameraPos = transform.localPosition;
        originalCameraRotation = transform.localRotation;
        originalParent = transform.parent;
        currentCameraMode = mode;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        ToggleScripts(false);

        if (currentCameraMode == CameraMode.photo)
        {
            Time.timeScale = 0;
        }
        else if (currentCameraMode == CameraMode.slowmotion)
        {
            Time.timeScale = originalTimeScale * slowmotionTimeScale;
        }
    }

    void TickMode()
    {
        CameraMovement();

        if (currentCameraMode == CameraMode.photo)
        {
            return;
        }
        else if (currentCameraMode == CameraMode.slowmotion)
        {
            Time.timeScale = originalTimeScale * slowmotionTimeScale;
            return;
        }
    }

    public string ScreenShotName(int width, int height)
    {
        return string.Format("{0}/../Screenshots/screen_{1}x{2}_{3}.png",
                             Application.dataPath,
                             width, height,
                             System.DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss"));
    }

    public void TakeScreenshot()
    {
#if !UNITY_4_3
#if !UNITY_WEBPLAYER
        TextureFormat textForm = nonTransp;
        if (transparent)
            textForm = transp;
        RenderTexture rt = new RenderTexture(resWidth * enlarge, resHeight * enlarge, 24);
        Camera.main.targetTexture = rt;
        Texture2D screenShot = new Texture2D(resWidth * enlarge, resHeight * enlarge, textForm, false);
        Camera.main.Render();
        RenderTexture.active = rt;
        screenShot.ReadPixels(new Rect(0, 0, resWidth * enlarge, resHeight * enlarge), 0, 0);
        Camera.main.targetTexture = null;
        RenderTexture.active = null;
        Destroy(rt);
        byte[] bytes = screenShot.EncodeToPNG();
        string filename = ScreenShotName(resWidth * enlarge, resHeight * enlarge);
        if (Directory.Exists(Application.dataPath + "/../Screenshots/") == false)
        {
            Directory.CreateDirectory(Application.dataPath + "/../Screenshots/");
        }
        System.IO.File.WriteAllBytes(filename, bytes);
        Debug.Log(string.Format("Took screenshot to: {0}", filename));
#endif
#endif
    }

    void CameraMovement()
    {
        var keyboard = Keyboard.current;
        var mouse = Mouse.current;
        if (keyboard == null || mouse == null) return;

        float vertical = 0f;
        if (keyboard.wKey.isPressed) vertical += 1f;
        if (keyboard.sKey.isPressed) vertical -= 1f;

        float horizontal = 0f;
        if (keyboard.dKey.isPressed) horizontal += 1f;
        if (keyboard.aKey.isPressed) horizontal -= 1f;

        if (vertical != 0f)
        {
            transform.localPosition = transform.localPosition + (transform.forward * vertical * 0.035f);
        }
        if (horizontal != 0f)
        {
            transform.localPosition = transform.localPosition + (transform.right * horizontal * 0.035f);
        }

        Vector2 mousePos = mouse.position.ReadValue();

        if (mouse.leftButton.wasPressedThisFrame)
        {
            mouseOrigin = mousePos;
            isRotating = true;
        }

        if (mouse.rightButton.wasPressedThisFrame)
        {
            mouseOrigin = mousePos;
            isPanning = true;
        }

        if (mouse.middleButton.wasPressedThisFrame)
        {
            mouseOrigin = mousePos;
            isZooming = true;
        }

        if (!mouse.leftButton.isPressed) isRotating = false;
        if (!mouse.rightButton.isPressed) isPanning = false;
        if (!mouse.middleButton.isPressed) isZooming = false;

        if (isRotating)
        {
            Vector3 pos = Camera.main.ScreenToViewportPoint(mousePos - (Vector2)mouseOrigin);
            transform.RotateAround(transform.localPosition, transform.right, -pos.y * turnSpeed);
            transform.RotateAround(transform.localPosition, Vector3.up, pos.x * turnSpeed);
        }

        if (isPanning)
        {
            Vector3 pos = Camera.main.ScreenToViewportPoint(mousePos - (Vector2)mouseOrigin);
            Vector3 move = new Vector3(pos.x * panSpeed, pos.y * panSpeed, 0);
            transform.Translate(move, Space.Self);
        }

        if (isZooming)
        {
            Vector3 pos = Camera.main.ScreenToViewportPoint(mousePos - (Vector2)mouseOrigin);
            Vector3 move = pos.y * zoomSpeed * transform.forward;
            transform.Translate(move, Space.World);
        }
    }

    void ToggleScripts(bool toggle)
    {
        if (toggle)
        {
            foreach (var script in cameraScriptToDisable)
                script.enabled = true;
        }
        else
        {
            foreach (var script in cameraScriptToDisable)
                script.enabled = false;
        }
    }

    IEnumerator AdvanceFrames()
    {
        for (int i = 0; i < framesToAdvance; i++)
        {
            Time.timeScale = 0.9f;
            yield return null;
            Time.timeScale = 0;
        }
    }

    enum CameraMode
    {
        normal = 0,
        photo = 1,
        slowmotion = 2
    }
}

#if UNITY_EDITOR
[CustomEditor(typeof(ScreenshotMode))]
public class ScreenshotModeEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        var screenshotMode = (target as ScreenshotMode);
        if (GUILayout.Button("Take Screenshot"))
        {
            screenshotMode.TakeScreenshot();
        }
    }
}
#endif
