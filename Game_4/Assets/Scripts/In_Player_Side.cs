using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class In_Player_Side : MonoBehaviour
{
    public Transform player;
    public Vector3 sidePlayer;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<Transform>();
    }
    void Update()
    {
        
        sidePlayer = new Vector3(player.position.x, player.position.y, player.position.z);
        transform.LookAt(sidePlayer);
        transform.eulerAngles = new Vector3(0, transform.eulerAngles.y, transform.eulerAngles.z);

    }
}
