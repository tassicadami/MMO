using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Move_Player : MonoBehaviour
{

    public float speed;
    private Vector3 moveVector;
    [SerializeField] float jumpForce;
    bool isGrounded;
    private Data data;
    public GameObject Data;
    [SerializeField] Transform cameraTransform;
    private Animator animator;
    private void Start()
    {
        data = Data.GetComponent<Data>();
        speed = data.player.Speed;
        jumpForce = data.player.JumpForce;
        animator = gameObject.GetComponent<Animator>();
    }
    void Update()
    {
        Vector3 cameraFoward = cameraTransform.forward;
        Vector3 cameraRight = cameraTransform.right;
        cameraFoward.y = 0;
        cameraRight.y = 0;


        moveVector.x = Input.GetAxis("Horizontal");
        moveVector.z = Input.GetAxis("Vertical");


        Vector3 forwardRelative = moveVector.z * cameraFoward;
        Vector3 rightRelative = moveVector.x * cameraRight;

        Vector3 moveDir = forwardRelative + rightRelative;

        
        
        if(moveVector.x != 0 || moveVector.z != 0)
        {

            animator.SetBool("Move", true);
        }
        else
        {
            
            animator.SetBool("Move", false);
            

        }
        if (Input.GetKey(KeyCode.LeftShift))
        {
            GetComponent<Rigidbody>().MovePosition(
            GetComponent<Rigidbody>().position + moveDir * (speed*1.25f) * Time.deltaTime);
        }
        else
        {
            GetComponent<Rigidbody>().MovePosition(
            GetComponent<Rigidbody>().position + moveDir * speed * Time.deltaTime);
        }
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (isGrounded==true)
            {
                GetComponent<Rigidbody>().AddForce(new Vector3(
                    GetComponent<Rigidbody>().velocity.x,
                    jumpForce, 
                    GetComponent<Rigidbody>().velocity.z),
                    ForceMode.Impulse);
                
            }
            
        }
        
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }
    private void OnCollisionExit(Collision collision)
    {
        if (collision.collider.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }
}
