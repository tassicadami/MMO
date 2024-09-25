using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rotate_Camera : MonoBehaviour
{
    private Data data;
    private float speed;
    public GameObject Data;
    [SerializeField] Transform mainCamera;
    [SerializeField] Transform ground;
    
    private void Start()
    {
        data = Data.GetComponent<Data>();
        speed = data.cameraSpeed;
    }
    
    
    // Update is called once per frame
    void Update()
    {


        
            transform.eulerAngles += speed * new Vector3(0,
            Input.GetAxis("Mouse X"), 0);
        
            
            
        
        
        
        
        
        
        
        
    }
}
