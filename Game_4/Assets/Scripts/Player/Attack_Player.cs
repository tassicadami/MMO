using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Attack_Player : MonoBehaviour
{
    public GameObject sword;

    public void Attack_false()
    {
        
        GetComponent<Animator>().SetBool("Attack", false);
        
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            sword.GetComponent<BoxCollider>().enabled = true;
            GetComponent<Animation>().Stop("Stop");
            GetComponent<Animator>().SetBool("DownUpSword", false);
            GetComponent<Animator>().SetBool("Attack", true);
            
        }
    }
}
