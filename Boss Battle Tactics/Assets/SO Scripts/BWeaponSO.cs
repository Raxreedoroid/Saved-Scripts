using UnityEngine;


public abstract class BWeaponSO : ScriptableObject
{
    public int id = -1; // Unique ID for pooling and starving
    public string weaponName; // For debugging and display purposes
    public float initialWeight = 5; // Higher weight means more likely to be chosen, also used for starving
    public float starvationDelta = 2; // How much weight is added when starved
    public float duration = 5f; // How long the weapon does its thing
    public float windowTime = 2; // How long the boss has to wait before using another weapon
    public int modsCapacity = 3; // How many mods can be applied to the weapon
    public GameObject prefab; // The prefab that will be instantiated when the weapon is used
    


}
