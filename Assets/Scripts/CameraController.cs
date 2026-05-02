using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    public float panSpeed = 14f;
    public float panBorderThickness = 50f;
    public float minX = -12f; 
    public float maxX = 12f; 

    void Start()
    {
        // Arka plan rengini açık mavi yap (Yedek olarak)
        if (Camera.main != null)
        {
            Camera.main.backgroundColor = new Color(0.5f, 0.7f, 1f);
            Camera.main.clearFlags = CameraClearFlags.SolidColor;
        }

        // Arka plan resmini yükle ve sahneye devasa bir duvar kağıdı olarak ekle
        Texture2D bgTexture = Resources.Load<Texture2D>("smooth_valley_bg");
        if (bgTexture != null)
        {
            GameObject bgObj = new GameObject("StoneAgeBackground");
            SpriteRenderer sr = bgObj.AddComponent<SpriteRenderer>();
            sr.sprite = Sprite.Create(bgTexture, new Rect(0, 0, bgTexture.width, bgTexture.height), new Vector2(0.5f, 0.5f));
            
            // Sahnenin tam ortasına ama kameranın arkasına (Z = 10) yerleştir. Hafif yukarı (Y = 1.5)
            bgObj.transform.position = new Vector3(0f, 1.5f, 10f); 
            // Boyutunu büyüt ki bütün sahneyi kaplasın
            bgObj.transform.localScale = new Vector3(10f, 10f, 1f); 
        }
    }

    void Update()
    {
        if (Time.timeScale == 0) return;
        if (GameManager.Instance != null && GameManager.Instance.isCameraLocked) return;

        Vector3 pos = transform.position;

        // YENİ INPUT SYSTEM KULLANIMI (Eski hatayı çözer)
        if (Mouse.current != null)
        {
            Vector2 mousePos = Mouse.current.position.ReadValue();
            
            // Fare sağ kenardaysa sağa kaydır
            if (mousePos.x >= Screen.width - panBorderThickness)
            {
                pos.x += panSpeed * Time.deltaTime;
            }
            // Fare sol kenardaysa sola kaydır
            if (mousePos.x <= panBorderThickness)
            {
                pos.x -= panSpeed * Time.deltaTime;
            }
        }
        
        // Klavye A-D veya Yön Tuşları
        if (Keyboard.current != null)
        {
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
            {
                pos.x += panSpeed * Time.deltaTime;
            }
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
            {
                pos.x -= panSpeed * Time.deltaTime;
            }
        }

        // Kameranın çok uzağa gitmesini engelle
        pos.x = Mathf.Clamp(pos.x, minX, maxX);

        transform.position = pos;
    }
}
