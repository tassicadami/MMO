using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Agr_Radius : MonoBehaviour
{
    public GameObject mob;
    private float reset = 10;
    private bool movingDown;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
        reset -= Time.deltaTime;
        if (reset < 0)
        {
            mob.GetComponent<AI_Mob>().agr = false;
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            
            mob.GetComponent<AI_Mob>().agr = true;
            reset = 10;
           
        }
    }
}
