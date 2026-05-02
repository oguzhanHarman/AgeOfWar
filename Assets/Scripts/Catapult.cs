using UnityEngine;
using System.Collections;

public class Catapult : MonoBehaviour
{
    public bool isPlayerCatapult;
    public float range = 5.5f;
    public float cooldown = 2.5f;
    public float damage = 30f;
    private float lastFireTime;
    
    private Sprite catapultSprite;
    private Sprite stoneSprite;

    void Start()
    {
        // Add a SpriteRenderer for visual appearance on top of the base
        SpriteRenderer sr = gameObject.AddComponent<SpriteRenderer>();
        sr.sprite = Resources.Load<Sprite>("catapult");
        sr.sortingOrder = 8;
        transform.localScale = new Vector3(0.42f, 0.42f, 1f);
        
        stoneSprite = Resources.Load<Sprite>("stone");
        
        // Flip correctly based on team
        if (sr != null) sr.flipX = !isPlayerCatapult;
    }

    void Update()
    {
        if (Time.timeScale == 0) return;

        if (Time.time - lastFireTime >= cooldown)
        {
            Unit target = FindClosestEnemyUnit();
            if (target != null)
            {
                FireAt(target);
                lastFireTime = Time.time;
            }
        }
    }

    Unit FindClosestEnemyUnit()
    {
        Unit[] units = FindObjectsOfType<Unit>();
        Unit closest = null;
        float minDist = range;

        foreach (Unit u in units)
        {
            if (u.isPlayerUnit != isPlayerCatapult)
            {
                float d = Mathf.Abs(u.transform.position.x - transform.position.x);
                if (d < minDist)
                {
                    minDist = d;
                    closest = u;
                }
            }
        }
        return closest;
    }

    void FireAt(Unit target)
    {
        // Animasyon oynat
        StartCoroutine(LaunchAnimate());

        GameObject stoneObj = new GameObject("CatapultStone");
        stoneObj.transform.position = transform.position + new Vector3(isPlayerCatapult ? 0.3f : -0.3f, 0.5f, -1f);
        
        SpriteRenderer sr = stoneObj.AddComponent<SpriteRenderer>();
        if (stoneSprite == null) stoneSprite = Resources.Load<Sprite>("stone");
        sr.sprite = stoneSprite;
        sr.sortingOrder = 9;
        stoneObj.transform.localScale = new Vector3(0.12f, 0.12f, 1f);

        StartCoroutine(AnimateStone(stoneObj, target));
    }

    IEnumerator LaunchAnimate()
    {
        // Geriye doğru yat (mancınık gerilir)
        transform.localRotation = Quaternion.Euler(0, 0, isPlayerCatapult ? -18f : 18f);
        yield return new WaitForSeconds(0.12f);
        // Öne doğru fırlat
        transform.localRotation = Quaternion.Euler(0, 0, isPlayerCatapult ? 12f : -12f);
        yield return new WaitForSeconds(0.18f);
        // Eski haline dön
        transform.localRotation = Quaternion.Euler(0, 0, 0);
    }

    IEnumerator AnimateStone(GameObject stoneObj, Unit target)
    {
        Vector3 startPos = stoneObj.transform.position;
        float t = 0;
        while (t < 1 && target != null)
        {
            t += Time.deltaTime * 1.5f;
            Vector3 currentPos = Vector3.Lerp(startPos, target.transform.position, t);
            currentPos.y += Mathf.Sin(t * Mathf.PI) * 1.5f; // Arc trajectory
            stoneObj.transform.position = currentPos;
            yield return null;
        }

        if (target != null)
        {
            target.TakeDamage(damage);
        }

        Destroy(stoneObj);
    }
}
