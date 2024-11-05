using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Weapon_Collision : MonoBehaviour
{
    //public GameObject mob;
    public Data data;
    public float damage;
    private void Start()
    {
        damage = data.swordDamage;
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.GetComponent<Mob>()==true)
        {
            other.gameObject.GetComponent<Mob>().HP -= damage;
            if (other.gameObject.GetComponent<Mob>().HP <= 0)
            {
                data.questController.KillingQuest(other.gameObject);
                data.player.CurrentExperience+=other.gameObject.GetComponent<Mob>().GiveExpierence;
                Destroy(other.gameObject);
            }
            
        }
    }
    
}
