using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Flags]
public enum TypeItem : byte
{
    None = 0,
    Weapon = 1,//2^0
    Tool = 2,//2^1
    Armor = 4,//2^2

}

[System.Serializable]
public class Item
{
    public int ID;
    public string name;
    public int MaxStack;
    public Sprite Sprite;
    public GameObject Reference;
    public TypeItem Type;
    
}

