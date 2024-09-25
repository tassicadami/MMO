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
        if (other.gameObject.GetComponent<Fermer>()==true)
        {
            other.gameObject.GetComponent<Fermer>().HP -= damage;
            if (other.gameObject.GetComponent<Fermer>().HP <= 0)
            {
                Destroy(other.gameObject);
            }
            
        }
    }
    
}
