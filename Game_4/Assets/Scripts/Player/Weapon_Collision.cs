using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Weapon_Collision : MonoBehaviour
{
    //public GameObject mob;
    public Data data;
    public GameObject itemInHand;
    public int damage;
    private void Start()
    {
        data = GameObject.FindGameObjectWithTag("Data").GetComponent<Data>();
        itemInHand = GameObject.FindGameObjectWithTag("Item_In_Hand");
        damage = itemInHand.GetComponent<ItemInGame>().damage;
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
