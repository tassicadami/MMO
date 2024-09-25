using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Move_Camera : MonoBehaviour
{
    private Data data;
    
    public GameObject Data;
    public float wheel_speed;
    // Start is called before the first frame update
    void Start()
    {
        
        data = Data.GetComponent<Data>();
        wheel_speed = data.cameraWheelSpeed;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetAxis("Mouse ScrollWheel") != 0)
            transform.position += transform.forward * Time.deltaTime *
                Input.GetAxis("Mouse ScrollWheel") * wheel_speed;
    }
}
