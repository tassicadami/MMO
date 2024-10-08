using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Active_Radius : MonoBehaviour
{
    public Data data;
    public bool shop = false;
    public GameObject UIShop;
    public GameObject[] playerUI;
    public GameObject keys;
    private void Update()
    {
        if(shop == true)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                if(data.player.player.GetComponentInChildren<Rotate_Camera>().enabled == false)
                {
                    PlayerUIActive();
                    keys.transform.GetChild(0).GetComponent<Text>().text = "open Shop";
                }
                else
                {
                    keys.transform.GetChild(0).GetComponent<Text>().text = "close Shop";
                    UIShop.SetActive(true);
                    PlayerUIDeActive();
                }
                
            }
            
        }
    }
    private void OnTriggerStay(Collider other)
    {
        if (other.GetComponent<Shop>() == true ) 
        {
            keys.transform.GetChild(0).gameObject.SetActive(true);
            
            shop = true;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.GetComponent<Shop>() == true)
        {
            keys.transform.GetChild(0).gameObject.SetActive(false);
            
            shop = false;
            PlayerUIActive();


        }
    }
    public void PlayerUIActive()
    {
        data.player.player.GetComponent<Move_Player>().enabled = true;
        UIShop.SetActive(false);
        foreach (GameObject i in playerUI)
        {
            if (i.GetComponent<Rotate_Camera>())
            {
                i.GetComponent<Rotate_Camera>().enabled = true;
                i.GetComponentInChildren<Move_Camera>().enabled = true;
            }
            else if(i.tag == "Inventory")
            {
                i.SetActive(false);
                i.GetComponentInParent<Inventory>().enabled = true;
            }
            else
            {
                i.SetActive(true);
            }

        }
    }
    public void PlayerUIDeActive()
    {
        data.player.player.GetComponent<Move_Player>().enabled = false;
        foreach (GameObject i in playerUI)
        {
            if (i.GetComponent<Rotate_Camera>())
            {
                i.GetComponent<Rotate_Camera>().enabled = false;
                i.GetComponentInChildren<Move_Camera>().enabled = false;
            }
            else if (i.tag == "Inventory")
            {
                i.SetActive(false);
                i.GetComponentInParent<Inventory>().enabled = false;
            }
            else
            {
                i.SetActive(false);
            }
            
        }
    }

}
