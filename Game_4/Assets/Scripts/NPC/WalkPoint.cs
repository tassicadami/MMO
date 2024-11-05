using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WalkPoint : MonoBehaviour
{
    public Data data;
    
    private void OnTriggerEnter(Collider other)
    {
        if (data.questController.data.player.player.GetComponent<Collider>()==other)
        {
            data.questController.WalkingQuest(gameObject.GetComponent<Collider>());
        }
        
    }
}
