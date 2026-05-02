using System.Collections;
using UnityEngine;
using TMPro;

public class Base : MonoBehaviour
{
    public bool isPlayerBase;
    public float maxHealth = 1000f;
    private float currentHealth;

    public TextMeshProUGUI healthText;
    private SpriteRenderer sr;

    void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthUI();
        sr = GetComponent<SpriteRenderer>();

        // Otomatik Görsel Ayarları (Kocaman çıkartma gibi durmaması için küçültüldü ve aşağı çekildi)
        transform.localScale = new Vector3(0.35f, 0.35f, 1f);

        // Kaleleri zorunlu olarak ekranın sağına ve soluna yerleştir (Kamera içinde görünsün diye 7 yapıldı)
        // Y pozisyonu -3.5f yapıldı ki alt kenardaki çirkin kesik kısım tamamen ekran dışına çıksın ve yere tam otursun.
        if (isPlayerBase)
        {
            transform.position = new Vector3(-7f, -3.5f, 0f);
        }
        else
        {
            transform.position = new Vector3(7f, -3.5f, 0f);
            if (sr != null)
            {
                sr.flipX = true; // Düşman kalesi bize baksın
            }
        }

        // Kalenin tepesine mancınık ekle
        GameObject catapultObj = new GameObject("Catapult");
        catapultObj.transform.SetParent(transform);
        catapultObj.transform.localPosition = new Vector3(0, 2.3f, -1f);
        Catapult cat = catapultObj.AddComponent<Catapult>();
        cat.isPlayerCatapult = isPlayerBase;
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        UpdateHealthUI();
        StartCoroutine(FlashRed());

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    IEnumerator FlashRed()
    {
        if (sr != null)
        {
            Color originalColor = sr.color;
            sr.color = Color.red; // Hasar yiyince kale kırmızı yanıp söner
            yield return new WaitForSeconds(0.15f);
            sr.color = originalColor;
        }
    }

    void UpdateHealthUI()
    {
        if (healthText != null)
        {
            string baseName = isPlayerBase ? "Player Base: " : "Enemy Base: ";
            healthText.text = baseName + currentHealth + " / " + maxHealth;
        }
    }

    void Die()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.GameOver(!isPlayerBase);
        }
        Destroy(gameObject);
    }

    // Kaba bir görsel Can Barı (Kalenin üstünde gözüken) ve Sayısal Can Göstergesi
    void OnGUI()
    {
        if (Camera.main == null) return;

        Vector3 screenPos = Camera.main.WorldToScreenPoint(transform.position + Vector3.up * 4f); // Kalenin tepesi
        if (screenPos.z > 0 && currentHealth > 0)
        {
            float ratio = currentHealth / maxHealth;
            int width = 100;
            int height = 10;
            float x = screenPos.x - (width / 2);
            float y = Screen.height - screenPos.y - 10;

            // Arka plan (Siyah)
            GUI.color = Color.black;
            GUI.DrawTexture(new Rect(x, y, width, height), Texture2D.whiteTexture);

            // Dolu Can Barı (Bize aitse yeşil, düşmansa kırmızı)
            GUI.color = isPlayerBase ? Color.green : Color.red;
            GUI.DrawTexture(new Rect(x, y, width * ratio, height), Texture2D.whiteTexture);
            
            // Sayısal Can Değeri
            GUI.color = Color.white;
            GUIStyle healthStyle = new GUIStyle(GUI.skin.label);
            healthStyle.fontSize = 12;
            healthStyle.alignment = TextAnchor.MiddleCenter;
            healthStyle.normal.textColor = Color.white;
            GUI.Label(new Rect(x - 10, y - 18, width + 20, 15), Mathf.CeilToInt(currentHealth) + "/" + Mathf.CeilToInt(maxHealth), healthStyle);
        }
    }
}
