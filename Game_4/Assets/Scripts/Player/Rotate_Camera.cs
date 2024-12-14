using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class Rotate_Camera : MonoBehaviour
{
    private Data data;
    private float speed;
    public GameObject Data;
    public int mouseSensivity;
    public float mouseX;
    public float mouseY;
    [SerializeField] Transform mainCamera;
    [SerializeField] Transform ground;
    
    private void Start()
    {
        data = Data.GetComponent<Data>();
        speed = data.cameraSpeed;
        mouseSensivity = data.player.mouseSensivity;
    }
    
    
    // Update is called once per frame
    void Update()
    {
        /*transform.eulerAngles += speed * new Vector3(0,
        Input.GetAxis("Mouse X"), 0);
        transform.eulerAngles -= speed * new Vector3(Input.GetAxis("Mouse Y"),
        0, 0);*/
        mouseX = transform.localEulerAngles.y + Input.GetAxis("Mouse X") * mouseSensivity;
        mouseY += Input.GetAxis("Mouse Y") * mouseSensivity;
        mouseY = Mathf.Clamp(mouseY, -60, 20);
        transform.localEulerAngles = new Vector3(-mouseY, mouseX, 0);

    }
}
