using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Attack_Player : MonoBehaviour
{
    private GameObject weapon;
    private Animator animator;

    private void Start()
    {
        weapon = GameObject.FindGameObjectWithTag("Item_In_Hand");
        animator = gameObject.GetComponent<Animator>();
    }
    public void Attack_false()
    {
        animator.SetInteger("Hand_Attack", 0);
        
        
        weapon.GetComponent<BoxCollider>().enabled = false;


    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            /* weapon.GetComponent<BoxCollider>().enabled = true;
             GetComponent<Animation>().Stop("Stop");
             GetComponent<Animator>().SetBool("DownUpSword", false);
             GetComponent<Animator>().SetBool("Attack", true);*/
            if (weapon.name == "Hand") 
            { 
                animator.SetInteger("Hand_Attack", animator.GetInteger("Hand_Attack") +1);
                weapon.GetComponent<BoxCollider>().enabled = true;
            }
            
        }
    }
}
