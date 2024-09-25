using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rotate_Player : MonoBehaviour
{
    [SerializeField] Transform rotateCamera;
    
    void Update()
    {
        
            //transform.rotation = rotateCamera.rotation;
            transform.rotation = Quaternion.Euler(0f, rotateCamera.rotation.eulerAngles.y, 0f);
        
        
    }
}
