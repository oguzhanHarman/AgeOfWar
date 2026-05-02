using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Unit : MonoBehaviour
{
    [Header("Unit Types")]
    public bool isPlayerUnit;
    public bool isRanged; // Okçu ise true yap
    public bool isCavalry; // Atlı ise true yap
    
    [Header("Stats")]
    public float maxHealth = 50f;
    private float currentHealth;
    public float damage = 5f;
    public float attackRange = 1.5f;
    public float attackCooldown = 1f;
    public float moveSpeed = 2f;
    public int killReward = 1;

    private float lastAttackTime;
    private Rigidbody2D rb;
    private Unit targetUnit;
    private Base targetBase;

    private float moveDirection;
    private SpriteRenderer sr;
    private float startY;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();

        if (gameObject.name.Contains("Cavalry"))
        {
            isCavalry = true;
            if (sr != null)
            {
                sr.sprite = Resources.Load<Sprite>("cavalry");
            }
        }

        // Stats Assignment based on type
        if (isRanged)
        {
            maxHealth = 40f;
            damage = 30f;
            attackRange = 4.2f;
            moveSpeed = 1.8f;
        }
        else if (isCavalry)
        {
            maxHealth = 100f;
            damage = 40f;
            attackRange = 1.8f;
            moveSpeed = 3.2f;
            killReward = 4;
        }
        else
        {
            maxHealth = 50f;
            damage = 10f;
            attackRange = 1.4f;
            moveSpeed = 2f;
        }

        currentHealth = maxHealth;
        moveDirection = isPlayerUnit ? 1f : -1f;

        // Otomatik Görsel Ayarları
        transform.localScale = isCavalry ? new Vector3(0.18f, 0.18f, 1f) : new Vector3(0.15f, 0.15f, 1f);

        if (sr != null)
        {
            if (isCavalry)
                sr.flipX = !isPlayerUnit;
            else
                sr.flipX = isPlayerUnit;
        }

        startY = transform.position.y;
        StartCoroutine(SpawnEffect());
    }

    IEnumerator SpawnEffect()
    {
        Vector3 targetScale = transform.localScale;
        transform.localScale = Vector3.zero;
        
        float t = 0;
        while (t < 1)
        {
            t += Time.deltaTime * 5f;
            transform.localScale = Vector3.Lerp(Vector3.zero, targetScale, t);
            yield return null;
        }
        transform.localScale = targetScale;
    }

    void Update()
    {
        FindTarget();

        if (targetUnit != null || targetBase != null)
        {
            float distanceToTarget = 0f;

            if (targetUnit != null)
            {
                distanceToTarget = Vector2.Distance(transform.position, targetUnit.transform.position);
            }
            else if (targetBase != null)
            {
                // Kaba bir mesafe ölçümü
                distanceToTarget = Mathf.Abs(transform.position.x - targetBase.transform.position.x);
            }

            if (distanceToTarget <= attackRange)
            {
                // Hedef menzilde, dur ve saldır
                rb.linearVelocity = Vector2.zero;

                if (Time.time >= lastAttackTime + attackCooldown)
                {
                    Attack();
                    lastAttackTime = Time.time;
                }
            }
            else
            {
                // Hedefe doğru yürü
                Move();
            }
        }
        else
        {
            // Hedef yoksa ileri yürü
            Move();
        }
    }

    void Move()
    {
        // Önümde dost asker var mı kontrol et (Kuyruk mantığı)
        bool allyInFront = false;
        Unit[] allUnits = FindObjectsOfType<Unit>();
        foreach (Unit u in allUnits)
        {
            if (u != this && u.isPlayerUnit == this.isPlayerUnit)
            {
                // Dost asker benim önümde mi?
                bool inFront = isPlayerUnit ? u.transform.position.x > transform.position.x : u.transform.position.x < transform.position.x;
                if (inFront)
                {
                    float dist = Mathf.Abs(u.transform.position.x - transform.position.x);
                    if (dist < 1.0f) // Önümdeki dost askerle arama 1 birim mesafe koy
                    {
                        allyInFront = true;
                        break;
                    }
                }
            }
        }

        if (rb != null)
        {
            if (allyInFront)
            {
                rb.linearVelocity = Vector2.zero; // Dost asker varsa dur (kuyruğa gir)
                transform.rotation = Quaternion.Euler(0, 0, 0); // Durunca düz dur
                transform.position = new Vector3(transform.position.x, startY, transform.position.z); // Zıplamayı durdur
            }
            else
            {
                rb.linearVelocity = new Vector2(moveDirection * moveSpeed, rb.linearVelocity.y);
                
                // Yürüme animasyonu (arka bacak/ön bacak hissiyatı için pendulum dönüş)
                float walkCycle = Mathf.Sin(Time.time * 20f);
                transform.rotation = Quaternion.Euler(0, 0, walkCycle * 15f);

                // Hafif zıplama
                float bob = Mathf.Abs(walkCycle) * 0.15f;
                transform.position = new Vector3(transform.position.x, startY + bob, transform.position.z);
            }
        }
    }

    void FindTarget()
    {
        targetUnit = null;
        targetBase = null;

        float closestDistance = Mathf.Infinity;

        // Bütün düşmanları bul
        Unit[] allUnits = FindObjectsOfType<Unit>();
        foreach (Unit u in allUnits)
        {
            if (u.isPlayerUnit != this.isPlayerUnit) // Düşman askeri
            {
                // Bize doğru önümüzde mi? Veya çok yakınımızda mı (hafif arkamızda kalmışsa bile vur)
                bool inFront = isPlayerUnit ? u.transform.position.x > transform.position.x - 2f : u.transform.position.x < transform.position.x + 2f;
                
                if (inFront)
                {
                    float distance = Vector2.Distance(transform.position, u.transform.position);
                    if (distance < closestDistance && distance <= attackRange + 5f) // Görme menzili
                    {
                        closestDistance = distance;
                        targetUnit = u;
                    }
                }
            }
        }

        // Asker yoksa kaleye saldır
        if (targetUnit == null)
        {
            Base[] allBases = FindObjectsOfType<Base>();
            foreach (Base b in allBases)
            {
                if (b.isPlayerBase != this.isPlayerUnit)
                {
                    targetBase = b;
                    break; 
                }
            }
        }
    }

    void Attack()
    {
        if (isRanged)
        {
            StartCoroutine(ArrowAnimation());
        }
        else
        {
            StartCoroutine(PunchAnimation());
            if (targetUnit != null)
            {
                targetUnit.TakeDamage(damage);
            }
            else if (targetBase != null)
            {
                targetBase.TakeDamage(damage);
            }
        }
    }

    IEnumerator ArrowAnimation()
    {
        // Okçunun hafifçe geriye eğilmesi (oku çekme efekti)
        float percent = 0;
        float windUpAngle = moveDirection * -20f;
        while (percent < 1)
        {
            percent += Time.deltaTime * 10f;
            transform.rotation = Quaternion.Euler(0, 0, Mathf.Lerp(0, windUpAngle, percent));
            yield return null;
        }

        // Karşı tarafa hafif alevli ok fırlat
        GameObject arrowObj = new GameObject("FlamingArrow");
        arrowObj.transform.position = transform.position + new Vector3(moveDirection * 0.4f, 0.2f, -1f);
        
        SpriteRenderer sr = arrowObj.AddComponent<SpriteRenderer>();
        // Using a built-in sprite or create a primitive
        sr.color = new Color(1f, 0.35f, 0f); // Alevli turuncu ok rengi
        sr.sortingOrder = 9;
        arrowObj.transform.localScale = new Vector3(0.18f, 0.04f, 1f);

        StartCoroutine(AnimateArrow(arrowObj));

        yield return new WaitForSeconds(0.12f);

        // Eski haline geri dönme
        percent = 0;
        while (percent < 1)
        {
            percent += Time.deltaTime * 10f;
            transform.rotation = Quaternion.Euler(0, 0, Mathf.Lerp(windUpAngle, 0, percent));
            yield return null;
        }
        transform.rotation = Quaternion.Euler(0, 0, 0);
    }

    IEnumerator AnimateArrow(GameObject arrowObj)
    {
        Vector3 startPos = arrowObj.transform.position;
        float t = 0;
        Vector3 targetPos = targetUnit != null ? targetUnit.transform.position : (targetBase != null ? targetBase.transform.position : startPos + new Vector3(moveDirection * attackRange, 0, 0));

        while (t < 1 && arrowObj != null)
        {
            t += Time.deltaTime * 2.8f;
            Vector3 currentPos = Vector3.Lerp(startPos, targetPos, t);
            currentPos.y += Mathf.Sin(t * Mathf.PI) * 0.4f; // Kavisli uçuş
            arrowObj.transform.position = currentPos;
            yield return null;
        }

        if (targetUnit != null) targetUnit.TakeDamage(damage);
        else if (targetBase != null) targetBase.TakeDamage(damage);

        Destroy(arrowObj);
    }

    IEnumerator PunchAnimation()
    {
        Vector3 originalPos = transform.position;
        
        // 1. Kolunu havaya ve geriye çekme
        float percent = 0;
        float windUpAngle = moveDirection * -35f;
        while (percent < 1)
        {
            percent += Time.deltaTime * 8f;
            transform.rotation = Quaternion.Euler(0, 0, Mathf.Lerp(0, windUpAngle, percent));
            yield return null;
        }

        // 2. Öne doğru yay çizerek rakibe vurma
        percent = 0;
        float strikeAngle = moveDirection * 45f;
        while (percent < 1)
        {
            percent += Time.deltaTime * 18f;
            transform.rotation = Quaternion.Euler(0, 0, Mathf.Lerp(windUpAngle, strikeAngle, percent));
            yield return null;
        }

        yield return new WaitForSeconds(0.08f);

        // 3. Eski haline dönme
        percent = 0;
        while (percent < 1)
        {
            percent += Time.deltaTime * 10f;
            transform.rotation = Quaternion.Euler(0, 0, Mathf.Lerp(strikeAngle, 0, percent));
            yield return null;
        }
        transform.rotation = Quaternion.Euler(0, 0, 0);
    }

    private bool isDead = false;

    public void TakeDamage(float amount)
    {
        if (isDead) return;

        currentHealth -= amount;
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
            sr.color = Color.red; // Hasar yiyince kırmızı ol
            yield return new WaitForSeconds(0.15f);
            sr.color = originalColor;
        }
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;

        // Ölen asker düşmansa oyuncuya altın/xp ver
        if (GameManager.Instance != null && !isPlayerUnit)
        {
            GameManager.Instance.AddMoney(killReward);
            int xpReward = isRanged ? 8 : 5;
            GameManager.Instance.AddXp(xpReward);
        }
        
        Destroy(gameObject);
    }

    // Basit Görsel Can Barı (Kırmızı/Yeşil) ve Sayısal Can Göstergesi
    void OnGUI()
    {
        if (Camera.main == null) return;

        Vector3 screenPos = Camera.main.WorldToScreenPoint(transform.position + Vector3.up * 1.5f);
        if (screenPos.z > 0 && currentHealth > 0)
        {
            float ratio = currentHealth / maxHealth;
            int width = 45;
            int height = 5;
            float x = screenPos.x - (width / 2);
            float y = Screen.height - screenPos.y - 10;

            // Arka plan (Siyah)
            GUI.color = Color.black;
            GUI.DrawTexture(new Rect(x, y, width, height), Texture2D.whiteTexture);

            // Dolu Can Barı (Bizim askerler yeşil, düşman kırmızı)
            GUI.color = isPlayerUnit ? Color.green : Color.red;
            GUI.DrawTexture(new Rect(x, y, width * ratio, height), Texture2D.whiteTexture);
            
            // Sayısal Can Değeri
            GUI.color = Color.white;
            GUIStyle healthStyle = new GUIStyle(GUI.skin.label);
            healthStyle.fontSize = 11;
            healthStyle.alignment = TextAnchor.MiddleCenter;
            healthStyle.normal.textColor = Color.white;
            GUI.Label(new Rect(x - 10, y - 14, width + 20, 15), Mathf.CeilToInt(currentHealth) + "/" + Mathf.CeilToInt(maxHealth), healthStyle);
        }
    }
}
