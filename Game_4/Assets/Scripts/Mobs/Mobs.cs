using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[System.Flags]
public enum TypeMob : byte
{
    None = 0,
    Fermer = 1,//2^0
    Test=2,//2^1


}
[System.Serializable]
public class Mobs
{
    public float HP;
    public float MaxHP;
    public float Damage;
    public int GiveExpierence;
    public TypeMob TypeMob;
}
