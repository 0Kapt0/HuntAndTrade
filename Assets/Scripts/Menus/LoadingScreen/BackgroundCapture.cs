using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.IO;
using UnityEditor.Toolbars;

public class BackgroundCapture : MonoBehaviour
{
    [SerializeField] private Image backgroundCapture;
    [SerializeField] GameObject loadingScreen;
    [SerializeField] GameObject mainMenu;

    public void Capture()
    {
        StartCoroutine(CaptureScreen());
    }
    
    private IEnumerator CaptureScreen()
    {
        mainMenu.SetActive(false);
        yield return new WaitForEndOfFrame();

        Texture2D rawTexture = ScreenCapture.CaptureScreenshotAsTexture();

        byte[] pngData = rawTexture.EncodeToPNG();

        Texture2D capturedTexture = new Texture2D(2, 2, TextureFormat.RGBA32, false, false);

        capturedTexture.LoadImage(pngData);
        capturedTexture.filterMode = FilterMode.Bilinear;
        capturedTexture.wrapMode = TextureWrapMode.Clamp;
        Destroy(rawTexture);

        Sprite capturedSprite = Sprite.Create(capturedTexture,new Rect(0,0,capturedTexture.width,capturedTexture.height),
            new Vector2(0.5f, 0.5f));

        backgroundCapture.sprite = capturedSprite;

        loadingScreen.SetActive(true);
    }
}
