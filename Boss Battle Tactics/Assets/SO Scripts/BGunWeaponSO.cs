using UnityEngine;

[CreateAssetMenu(fileName = "BGunWeaponSO", menuName = "Scriptable Objects/BWeapons/BGunWeaponSO")]
public class BGunWeaponSO : BWeaponSO
{
    public float baseDamage; //Implemented
    public int baseNumberOfBullets; //Implemented
    public float baseSpread; //Implemented
    public float baseAccuracy; //Implemented
    public float baseTimeBetweenShots; //Implemented
    public float baseTimeBetweenBursts; //Implemented, Shown to the player as attack speed
    public float baseAimSpeed; //Implemented
    public float baseBulletSpeed; //Implemented
}
