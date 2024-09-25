using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Attack_Range : MonoBehaviour
{
    public GameObject mob;
    public Data data;
    public float Damage;
    
    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            mob.GetComponent<Animator>().SetBool("Attack", true);
            mob.GetComponent<Animator>().SetBool("Walk", false);

        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            mob.GetComponent<Animator>().SetBool("Attack", false);
            mob.GetComponent<Animator>().SetBool("Walk", true);
            
        }
    }
}
