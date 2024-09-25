using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Down_Up_Sword : MonoBehaviour
{
    public GameObject sword;
    public void DownUpSword_false()
    {
        GetComponent<Animator>().SetBool("DownUpSword", false);
        sword.GetComponent<BoxCollider>().enabled = true;
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            if (GetComponent<Animator>().GetBool("DownUpSword") == true)
            {
                DownUpSword_false();
            }
            else
            {
                GetComponent<Animation>().Stop("Stop");
                GetComponent<Animator>().SetBool("DownUpSword", true);
                sword.GetComponent<BoxCollider>().enabled = false;
            }
            

        }
    }
}
