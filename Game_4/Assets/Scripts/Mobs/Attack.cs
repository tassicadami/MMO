using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Attack : MonoBehaviour
{
    public GameObject mob;
    public Data data;
    public float Damage;
    
    public void Active()
    {
        
        data.player.HP -= Damage;
        
    }
    public void DeActive()
    {
        mob.GetComponent<Animator>().SetBool("Walk", true);
        mob.GetComponent<Animator>().SetBool("Attack", false);
    }
}
