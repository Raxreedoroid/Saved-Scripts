
using System;
using UnityEngine;

[Serializable]
public class HitboxData
{
    [Header("Hitbox Visuals")]
    public Sprite sprite;
    public Color color;
    public bool invertable;

    public HitboxCollision collision;
    
    
    [Header("Hitbox Modifiers")]
    public float damage;
    
}
[Serializable]
public class HitboxCollision
{
    public float width;
    public float height;
    public float xOffset;
    public float yOffset;
    public float rotation;
    public float timeAlive;
}


