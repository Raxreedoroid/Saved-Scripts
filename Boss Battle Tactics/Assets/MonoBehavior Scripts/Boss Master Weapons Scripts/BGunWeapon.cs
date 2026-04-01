using UnityEngine;

public class BGunWeapon : MonoBehaviour, IBWeapon
{
    public BBullet bulletPrefab;
    public BGunWeaponSO weaponSO;
    public bool flipFix = true;
    public SpriteRenderer sr;
    


    RTimer shotTimer;
    RTimer burstTimer;
    Transform target;
    Pool<BBullet> bulletPool;
    
    public void Initialize()
    {
        shotTimer = new RTimer(weaponSO.baseTimeBetweenShots, false);
        burstTimer = new RTimer(weaponSO.baseTimeBetweenBursts);
        GameObject pool = new GameObject("BulletPool");
        pool.transform.parent = null;
        pool.transform.position = Vector3.zero;
        bulletPool = new Pool<BBullet>(bulletPrefab, 20, pool.transform);
        shotTimer.OnTimeEnd += () =>
        {
            if (numOfShots < weaponSO.baseNumberOfBullets)
            {
                Shoot();
                numOfShots++;

            }
            else
            {
                numOfShots = 0;
                shotTimer.Stop();
                burstTimer.Resume();
            }
        };
        burstTimer.OnTimeEnd += () => shotTimer.Resume();
        sr = GetComponent<SpriteRenderer>();
    }
    int numOfShots = 0;
    public void Aim(float deltaTime)
    {
        Vector2 direction = target.position - transform.position;
        float targetAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        float angle = Mathf.LerpAngle(transform.eulerAngles.z, targetAngle, weaponSO.baseAimSpeed * deltaTime);

        transform.rotation = Quaternion.Euler(0, 0, angle);
        
        if (TryGetComponent<SpriteRenderer>(out var sr)) sr.flipY = flipFix && Mathf.Cos(Mathf.Deg2Rad * angle) < 0;
        
        
    }

    public void Shoot()
    {
        BBullet bullet = bulletPool.Get();

        bullet.damage = weaponSO.baseDamage;
        float accuracyAngle = 0;

        if (weaponSO.baseAccuracy < 100)
        {
            float missPercent = 1 - (weaponSO.baseAccuracy) / 100f;
            float randomOffset = Random.Range(-missPercent, missPercent);
            accuracyAngle = randomOffset * 180f;

        }

        float spreadAngle = 0;
        //Calculate spread
        if (weaponSO.baseSpread > 0)
        {
            float maxAngle = (weaponSO.baseSpread / 100f) * 180f;
            float t = (weaponSO.baseNumberOfBullets > 1) ? ((float)numOfShots / (weaponSO.baseNumberOfBullets - 1)) : 0.5f;
            spreadAngle = Mathf.Lerp(-maxAngle, maxAngle, t);
        }



        Vector2 newDir = Quaternion.Euler(0, 0, spreadAngle + accuracyAngle) * transform.right;

        bullet.transform.position = transform.position;
        bullet.transform.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(newDir.y, newDir.x) * Mathf.Rad2Deg);
        bullet.rb.linearVelocity = newDir * weaponSO.baseBulletSpeed;
    }
    public void OnEnd()
    {
        shotTimer.Stop();
        burstTimer.Stop();
        sr.enabled = false;
        print("BGunWeapon onEnd called");
    }

    public void OnStart()
    {
        numOfShots = 0;
        sr.enabled = true;
        shotTimer.Reset();
        shotTimer.Duration = weaponSO.baseTimeBetweenShots;
        

        burstTimer.Reset();
        burstTimer.Duration = weaponSO.baseTimeBetweenBursts;
        burstTimer.Resume();

        print("BGunWeapon onStart called");
    }

    public void OnUpdate(float deltaTime)
    {
        shotTimer.TickTime(true, deltaTime);
        burstTimer.TickTime(true, deltaTime);
        Aim(deltaTime);
        print("BGunWeapon onUpdate called");
    }

    public void OnWindowUpdate(float deltaTime)
    {
        // Mostly Visuals
        print("BGunWeapon onWindowUpdate called");
    }

    public void OnWindowEnd()
    {
        // Mostly Visuals
        print("BGunWeapon onWindowEnd called");
    }

    public void SetTarget(Transform _target)
    {
        target = _target;
    }

    public void SetSO(BWeaponSO so)
    {
        weaponSO = (BGunWeaponSO) so;
    }
}
