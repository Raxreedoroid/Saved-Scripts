using UnityEngine;
using System.Collections.Generic;

public class Boss : MonoBehaviour
{
    public SpriteRenderer sr;
    public BWeaponManager weaponManager;
    public List<BWeaponSO> weapons;
    public Transform target;
    void Start()
    {
        weaponManager = new BWeaponManager(weapons);
        
        print(weaponManager.DebugString());
        

        target = GameObject.FindGameObjectWithTag("Player").transform;
        foreach (var weapon in weaponManager.weapons)
        {
                weapon.Instance.GetComponent<IBWeapon>().SetTarget(target);
        }
        weaponManager.Start();

    }
    public IBWeapon CurrentWeapon
    {
        get
        {
            GameObject instance = weaponManager.CurrentWeapon.Instance;
            if (instance != null) return instance.GetComponent<IBWeapon>();
            else return null;
        }
    }

    void Update()
    {
        weaponManager.TickTimers(true, true, Time.deltaTime);

        print(weaponManager.DebugString());
        
    }
}
