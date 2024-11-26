using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class AI_Mob : MonoBehaviour
{
    public GameObject player;
    private NavMeshAgent navmesh;
    public Transform[] movingPosition;
    System.Random random = new System.Random();
    public bool agr;
    public Transform nextPosition;
    private void Start()
    {
        agr = false;
        nextPosition = transform;
        navmesh = GetComponent<NavMeshAgent>();
        player = GameObject.FindGameObjectWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {
        
        if (agr == true)
        {
            navmesh.destination = player.transform.position;
        }
        else
        {
            if(transform.position.x == nextPosition.position.x && transform.position.z == nextPosition.position.z)
            {
                nextPosition = movingPosition[random.Next(0, movingPosition.Length)];
            }
            
            navmesh.destination = nextPosition.position;
        }
        
    }
    
}
