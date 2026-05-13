using System.Collections;
using UnityEngine;
using TMPro;

public enum Difficulty { Easy, Normal, Hard }

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Game Settings")]
    public Difficulty botDifficulty = Difficulty.Normal;
    private bool gameStarted = false;
    private float gameTimer = 0f;
    
    [Header("Meteor Shower")]
    private float lastMeteorTime = -60f;
    private float meteorCooldown = 60f;
    private bool isZoomedOut = false;
    public bool isCameraLocked = false;
    public bool isGameOver = false;
    public bool isPlayerWin = false;

    [Header("Economy & Progression")]
    public int money = 0;
    public TextMeshProUGUI moneyText;
    public int xp = 0;
    public TextMeshProUGUI xpText;
    
    [Header("Special Attack")]
    public int specialAttackCost = 1000;
    public float specialAttackDamage = 100f;

    [Header("Bases")]
    public Base playerBase;
    public Base enemyBase;
    
    [Header("Spawning")]
    public Transform playerSpawnPoint;
    public GameObject cavemanPrefab;
    public int cavemanCost = 5;
    public GameObject archerPrefab;
    public int archerCost = 10;
    private bool isPaused = false;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        money = 5; // Inspector'ı ezip başlangıç parasını tam 5 yap
        xp = 0; // Başlangıç XP'si 0
        
        // Oyunu durdur ve menüyü bekle
        Time.timeScale = 0;
        
        // Butonların yazılarını ve resimlerini otomatik ayarla
        SetupButtons();

        UpdateUI();
    }

    void SetupButtons()
    {
        // Savaşçı Butonu
        GameObject sBtnObj = GameObject.Find("SavasciButon");
        if (sBtnObj != null)
        {
            UnityEngine.UI.Image img = sBtnObj.GetComponent<UnityEngine.UI.Image>();
            if (img != null && cavemanPrefab != null)
            {
                img.sprite = cavemanPrefab.GetComponent<SpriteRenderer>().sprite;
                img.color = Color.white;
            }

            RectTransform rt = sBtnObj.GetComponent<RectTransform>();
            if (rt != null)
            {
                rt.anchorMin = new Vector2(0, 1);
                rt.anchorMax = new Vector2(0, 1);
                rt.pivot = new Vector2(0, 1);
                rt.anchoredPosition = new Vector2(20, -110);
                rt.sizeDelta = new Vector2(70, 70);
            }

            TextMeshProUGUI sText = sBtnObj.GetComponentInChildren<TextMeshProUGUI>();
            if (sText != null) 
            {
                sText.text = "5 Altın";
                sText.color = Color.yellow;
                sText.fontSize = 15;
                sText.alignment = TextAlignmentOptions.Center;
                RectTransform textRt = sText.GetComponent<RectTransform>();
                if (textRt != null)
                {
                    textRt.anchoredPosition = new Vector2(0, -48);
                }
            }
        }

        // Okçu Butonu
        GameObject oBtnObj = GameObject.Find("OkcuButon");
        if (oBtnObj != null)
        {
            UnityEngine.UI.Image img = oBtnObj.GetComponent<UnityEngine.UI.Image>();
            if (img != null && archerPrefab != null)
            {
                img.sprite = archerPrefab.GetComponent<SpriteRenderer>().sprite;
                img.color = Color.white;
            }

            RectTransform rt = oBtnObj.GetComponent<RectTransform>();
            if (rt != null)
            {
                rt.anchorMin = new Vector2(0, 1);
                rt.anchorMax = new Vector2(0, 1);
                rt.pivot = new Vector2(0, 1);
                rt.anchoredPosition = new Vector2(100, -110);
                rt.sizeDelta = new Vector2(70, 70);
            }

            TextMeshProUGUI oText = oBtnObj.GetComponentInChildren<TextMeshProUGUI>();
            if (oText != null) 
            {
                oText.text = "10 Altın";
                oText.color = Color.yellow;
                oText.fontSize = 15;
                oText.alignment = TextAlignmentOptions.Center;
                RectTransform textRt = oText.GetComponent<RectTransform>();
                if (textRt != null)
                {
                    textRt.anchoredPosition = new Vector2(0, -48);
                }
            }
        }

        // Atlı Butonu
        GameObject aBtnObj = GameObject.Find("AtliButon");
        if (aBtnObj == null && sBtnObj != null)
        {
            aBtnObj = Instantiate(sBtnObj, sBtnObj.transform.parent);
            aBtnObj.name = "AtliButon";
            UnityEngine.UI.Button btn = aBtnObj.GetComponent<UnityEngine.UI.Button>();
            if (btn != null)
            {
                btn.onClick.RemoveAllListeners();
                btn.onClick.AddListener(SpawnCavalry);
            }
        }

        if (aBtnObj != null)
        {
            UnityEngine.UI.Image img = aBtnObj.GetComponent<UnityEngine.UI.Image>();
            if (img != null)
            {
                img.sprite = Resources.Load<Sprite>("cavalry");
                img.color = Color.white;
            }

            RectTransform rt = aBtnObj.GetComponent<RectTransform>();
            if (rt != null)
            {
                rt.anchorMin = new Vector2(0, 1);
                rt.anchorMax = new Vector2(0, 1);
                rt.pivot = new Vector2(0, 1);
                rt.anchoredPosition = new Vector2(180, -110);
                rt.sizeDelta = new Vector2(70, 70);
            }

            TextMeshProUGUI aText = aBtnObj.GetComponentInChildren<TextMeshProUGUI>();
            if (aText != null) 
            {
                aText.text = "20 Altın";
                aText.color = Color.yellow;
                aText.fontSize = 15;
                aText.alignment = TextAlignmentOptions.Center;
                RectTransform textRt = aText.GetComponent<RectTransform>();
                if (textRt != null)
                {
                    textRt.anchoredPosition = new Vector2(0, -48);
                }
            }
        }
    }

    void Update()
    {
        if (gameStarted)
        {
            gameTimer += Time.deltaTime;
        }
    }

    public void StartGame(Difficulty diff)
    {
        if (gameStarted) return; // Menüye çok kez basıldığında bug'ı önlemek için

        botDifficulty = diff;
        gameStarted = true;
        Time.timeScale = 1;
        StartCoroutine(PassiveIncome());
    }

    IEnumerator PassiveIncome()
    {
        while (true)
        {
            yield return new WaitForSeconds(2f); // 2 saniyede 1 altın
            money += 1;
            UpdateUI();
        }
    }

    public void AddMoney(int amount)
    {
        money += amount;
        UpdateUI();
    }

    public void AddXp(int amount)
    {
        xp += amount;
        UpdateUI();
    }

    public void SpawnCaveman()
    {
        if (UnityEngine.EventSystems.EventSystem.current != null &&
            UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject != null &&
            UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject.name == "AtliButon")
        {
            return;
        }
        SpawnSpecificUnit(cavemanPrefab, cavemanCost);
    }

    public void SpawnArcher()
    {
        SpawnSpecificUnit(archerPrefab, archerCost);
    }

    public void SpawnCavalry()
    {
        if (!gameStarted) return;
        if (money >= 20)
        {
            money -= 20;
            UpdateUI();
            Vector3 spawnPos = playerBase != null ? playerBase.transform.position + new Vector3(2.2f, -0.5f, -1f) : playerSpawnPoint.position;
            GameObject newUnit = Instantiate(cavemanPrefab, spawnPos, Quaternion.identity);
            newUnit.name = "CavalryUnit";
            Unit unitScript = newUnit.GetComponent<Unit>();
            if (unitScript != null)
            {
                unitScript.isPlayerUnit = true;
            }
        }
    }

    private void SpawnSpecificUnit(GameObject prefab, int cost)
    {
        if (!gameStarted) return; // Oyun başlamadıysa asker üretme

        if (money >= cost)
        {
            money -= cost;
            UpdateUI();
            
            // Bizim kalemizin DİBİNDEN İLERİSİ (Sıkışmaması için X offseti +2.2f yapıldı)
            Vector3 spawnPos = playerBase != null ? playerBase.transform.position + new Vector3(2.2f, -0.5f, -1f) : playerSpawnPoint.position;

            GameObject newUnit = Instantiate(prefab, spawnPos, Quaternion.identity);
            Unit unitScript = newUnit.GetComponent<Unit>();
            if (unitScript != null)
            {
                unitScript.isPlayerUnit = true;
            }
        }
        else
        {
            Debug.Log("Not enough money for " + prefab.name + "!");
        }
    }

    void UpdateUI()
    {
        if (moneyText != null)
        {
            moneyText.text = "Altin: " + money;
        }
        if (xpText != null)
        {
            xpText.text = "XP: " + xp;
        }
    }

    void OnGUI()
    {
        // Büyük ve güzel font stili
        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = 24;
        style.fontStyle = FontStyle.Bold;
        style.normal.textColor = Color.white;

        if (isGameOver)
        {
            // OYUN SONU EKRANI
            GUI.Box(new Rect(Screen.width/2 - 200, Screen.height/2 - 150, 400, 300), "OYUN BİTTİ");

            GUIStyle resultStyle = new GUIStyle(GUI.skin.label);
            resultStyle.fontSize = 32;
            resultStyle.fontStyle = FontStyle.Bold;
            resultStyle.alignment = TextAnchor.MiddleCenter;

            if (isPlayerWin)
            {
                resultStyle.normal.textColor = Color.green;
                GUI.Label(new Rect(Screen.width/2 - 180, Screen.height/2 - 90, 360, 40), "★ ★ YOU WIN! ★ ★", resultStyle);
                
                GUIStyle smallStyle = new GUIStyle(GUI.skin.label);
                smallStyle.fontSize = 16;
                smallStyle.alignment = TextAnchor.MiddleCenter;
                smallStyle.normal.textColor = Color.white;
                GUI.Label(new Rect(Screen.width/2 - 180, Screen.height/2 - 40, 360, 30), "Tebrikler! Düşman Kalesini Yıktın!", smallStyle);
            }
            else
            {
                resultStyle.normal.textColor = Color.red;
                GUI.Label(new Rect(Screen.width/2 - 180, Screen.height/2 - 90, 360, 40), "🔥 YOU LOSE :( 🔥", resultStyle);

                GUIStyle smallStyle = new GUIStyle(GUI.skin.label);
                smallStyle.fontSize = 16;
                smallStyle.alignment = TextAnchor.MiddleCenter;
                smallStyle.normal.textColor = Color.white;
                GUI.Label(new Rect(Screen.width/2 - 180, Screen.height/2 - 40, 360, 30), "Üzgünüz! Kalen Yıkıldı!", smallStyle);
            }

            if (GUI.Button(new Rect(Screen.width/2 - 100, Screen.height/2 + 30, 200, 40), "TEKRAR OYNA"))
            {
                UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
            }
        }
        else if (!gameStarted)
        {
            // ANA MENÜ EKRANI
            GUI.Box(new Rect(Screen.width/2 - 250, Screen.height/2 - 180, 500, 320), "AGE OF WAR");
            
            GUIStyle menuTitleStyle = new GUIStyle(GUI.skin.label);
            menuTitleStyle.fontSize = 20;
            menuTitleStyle.fontStyle = FontStyle.Bold;
            menuTitleStyle.alignment = TextAnchor.MiddleCenter;
            menuTitleStyle.normal.textColor = Color.white;

            GUI.Label(new Rect(Screen.width/2 - 100, Screen.height/2 - 140, 200, 30), "Zorluk Seçin", menuTitleStyle);

            GUIStyle diffStyle = new GUIStyle(GUI.skin.label);
            diffStyle.fontSize = 13;
            diffStyle.normal.textColor = Color.yellow;

            // Kolay Mod
            if (GUI.Button(new Rect(Screen.width/2 - 220, Screen.height/2 - 80, 120, 35), "KOLAY"))
            {
                StartGame(Difficulty.Easy);
            }
            GUI.Label(new Rect(Screen.width/2 - 80, Screen.height/2 - 75, 300, 30), "Askerler çok yavaş gelir, sakin bir oyun sunar.", diffStyle);

            // Normal Mod
            if (GUI.Button(new Rect(Screen.width/2 - 220, Screen.height/2 - 30, 120, 35), "NORMAL"))
            {
                StartGame(Difficulty.Normal);
            }
            GUI.Label(new Rect(Screen.width/2 - 80, Screen.height/2 - 25, 300, 30), "Standart Çağlar Boyu Savaş deneyimi.", diffStyle);

            // Zor Mod
            if (GUI.Button(new Rect(Screen.width/2 - 220, Screen.height/2 + 20, 120, 35), "ZOR"))
            {
                StartGame(Difficulty.Hard);
            }
            GUI.Label(new Rect(Screen.width/2 - 80, Screen.height/2 + 25, 300, 30), "Düşman çok hızlı asker üretir, devasa ordu kurar.", diffStyle);
        }
        else
        {
            // OYUN İÇİ UI (Altın ve Süre)
            // Sol Üst Altın Göstergesi
            GUI.color = Color.yellow;
            GUI.Label(new Rect(20, 20, 200, 40), "Altın: " + money, style);

            // Sol Üst XP Göstergesi (Mavi)
            GUIStyle xpStyle = new GUIStyle(style);
            xpStyle.fontSize = 18;
            GUI.color = Color.cyan;
            GUI.Label(new Rect(20, 52, 200, 30), "XP: " + xp, xpStyle);

            // Orta Üst Süre Göstergesi
            GUI.color = Color.white;
            int minutes = Mathf.FloorToInt(gameTimer / 60F);
            int seconds = Mathf.FloorToInt(gameTimer - minutes * 60);
            string timeStr = string.Format("{0:00}:{1:00}", minutes, seconds);
            GUI.Label(new Rect(Screen.width/2 - 40, 20, 100, 40), timeStr, style);

            // Sağ Üst Duraklatma (Pause/Resume) Butonu
            GUI.color = Color.white;
            if (GUI.Button(new Rect(Screen.width - 200, 20, 85, 30), isPaused ? "RESUME ▶️" : "DURDUR ⏸️"))
            {
                isPaused = !isPaused;
                Time.timeScale = isPaused ? 0f : 1f;
            }

            // Sağ Üst Restart Butonu
            if (GUI.Button(new Rect(Screen.width - 105, 20, 85, 30), "RESTART 🔄"))
            {
                Time.timeScale = 1f;
                UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
            }

            // Kamera Uzaklaştırma (Tam Ekran Savaş Alanı) Butonu
            if (GUI.Button(new Rect(Screen.width/2 + 30, 60, 140, 30), isZoomedOut ? "Kamerayı Yakınlaştır" : "Tam Ekran Gör"))
            {
                isZoomedOut = !isZoomedOut;
                Camera.main.orthographicSize = isZoomedOut ? 9f : 5f;
                if (isZoomedOut) Camera.main.transform.position = new Vector3(0, 0, -10f);
            }

            // Kamera Kilitleme Toggle
            if (GUI.Button(new Rect(Screen.width/2 + 180, 60, 120, 30), isCameraLocked ? "Kilitli 🔒📷" : "Kamerayı Kitle"))
            {
                isCameraLocked = !isCameraLocked;
            }

            // Meteor Yağmuru Butonu (50 XP ve 1 Dk Cooldown)
            float timeSinceMeteor = Time.time - lastMeteorTime;
            bool onCooldown = timeSinceMeteor < meteorCooldown;
            bool canUseMeteor = !onCooldown && (xp >= 50);
            GUI.color = canUseMeteor ? Color.red : (onCooldown ? Color.gray : Color.yellow);
            
            string meteorText = onCooldown ? $"☄️ Meteor Bekleniyor ({Mathf.CeilToInt(meteorCooldown - timeSinceMeteor)}sn)" : 
                               (xp >= 50 ? "☄️ METEOR YAĞMURU ☄️\n(50 XP - HAZIR!)" : $"☄️ Meteor için XP Yetersiz\n({xp}/50 XP)");
                               
            if (GUI.Button(new Rect(Screen.width/2 + 30, 100, 220, 45), meteorText) && canUseMeteor)
            {
                xp -= 50;
                UpdateUI();
                StartCoroutine(SpawnMeteorShower());
                lastMeteorTime = Time.time;
            }
        }
    }

    // ÖNEMLİ MEKANİK: Meteor Yağmuru Co-routine Yapısı
    IEnumerator SpawnMeteorShower()
    {
        // 20 tane rastgele küçük meteor düşür (5 saniye)
        for (int i = 0; i < 20; i++)
        {
            float randomX = Random.Range(-12f, 12f); // Bütün haritaya random düşsün
            Vector3 startPos = new Vector3(randomX + 4f, 10f, -2f);
            Vector3 targetPos = new Vector3(randomX, -3f, -2f);
            
            GameObject meteorObj = new GameObject("Meteor");
            meteorObj.transform.position = startPos;
            
            SpriteRenderer sr = meteorObj.AddComponent<SpriteRenderer>();
            sr.sprite = Resources.Load<Sprite>("meteor_fireball");
            sr.sortingOrder = 10;
            meteorObj.transform.localScale = new Vector3(0.35f, 0.35f, 1f);
            
            StartCoroutine(AnimateMeteor(meteorObj, targetPos));
            yield return new WaitForSeconds(0.25f);
        }

        // DERSTE ANLATILACAK BİLGİ: FindObjectsOfType ile tüm birimleri çekip düşmana hasar verme
        Unit[] allUnits = FindObjectsOfType<Unit>();
        foreach (Unit u in allUnits)
        {
            if (!u.isPlayerUnit)
            {
                u.TakeDamage(10);
            }
        }
        
        if (enemyBase != null)
        {
            enemyBase.TakeDamage(10);
        }
    }

    IEnumerator AnimateMeteor(GameObject meteorObj, Vector3 targetPos)
    {
        Vector3 startPos = meteorObj.transform.position;
        float t = 0;
        while (t < 1)
        {
            t += Time.deltaTime * 2f;
            meteorObj.transform.position = Vector3.Lerp(startPos, targetPos, t);
            yield return null;
        }
        
        // Çarpma anında beyaz bir parlama efekti yaratıp yok et
        SpriteRenderer sr = meteorObj.GetComponent<SpriteRenderer>();
        sr.color = Color.white;
        meteorObj.transform.localScale = new Vector3(1f, 1f, 1f);
        yield return new WaitForSeconds(0.1f);
        Destroy(meteorObj);
    }

    public void UseSpecialAttack()
    {
        if (!gameStarted) return;

        if (xp >= specialAttackCost)
        {
            xp -= specialAttackCost;
            UpdateUI();
            
            // Damage all enemy units
            Unit[] allUnits = FindObjectsOfType<Unit>();
            foreach (Unit u in allUnits)
            {
                if (!u.isPlayerUnit)
                {
                    u.TakeDamage(specialAttackDamage);
                }
            }
            Debug.Log("Special Attack Used!");
        }
        else
        {
            Debug.Log("Not enough XP for Special Attack!");
        }
    }
    
    public void GameOver(bool playerWon)
    {
        isGameOver = true;
        isPlayerWin = playerWon;
        Time.timeScale = 0; 
    }
}
