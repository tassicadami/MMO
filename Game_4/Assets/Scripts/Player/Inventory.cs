using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    public Data data;
    public GameObject inventorySlots;
    public GameObject selectedInventorySlot;

    void Start()
    {
        
    }

    
    void Update()
    {
        /*if (Input.GetMouseButtonDown(0))
        {
            if (Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out RaycastHit hit))
            {
                if (hit.transform.tag == "Inventory_Slot")
                {
                    selectedInventorySlot = hit.transform.gameObject;
                }
            }
        }*/
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            
            if(inventorySlots.activeSelf == true)
            {
                inventorySlots.SetActive(false);
            }
            else
            {
                inventorySlots.SetActive(true);
            }
        }
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            ActiveItem(1);
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            ActiveItem(2);
        }
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            ActiveItem(3);
        }
        if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            ActiveItem(4);
        }
        if (Input.GetKeyDown(KeyCode.Alpha5))
        {
            ActiveItem(5);
        }
        if (Input.GetKeyDown(KeyCode.Alpha6))
        {
            ActiveItem(6);
        }
        if (Input.GetKeyDown(KeyCode.Alpha7))
        {
            ActiveItem(7);
        }
        if (Input.GetKeyDown(KeyCode.Alpha8))
        {
            ActiveItem(8);
        }
    }



    public void ActiveItem(int hotBarHotKey)
    {
        if (GameObject.FindGameObjectsWithTag("Item_In_Hand").Length <= 1)
        {
            GameObject item;
            item = Instantiate(data.inventoryItemSlots[hotBarHotKey - 1].GetComponent<ItemSlot>().item,
                GameObject.FindWithTag("Item_In_Hand").transform.position,
                Quaternion.identity);
            item.transform.SetParent(GameObject.FindWithTag("Item_In_Hand").transform.parent);
            item.tag = "Item_In_Hand";
            Destroy(GameObject.FindGameObjectsWithTag("Item_In_Hand")[0]);
        }
        else
        {
            Destroy(GameObject.FindGameObjectsWithTag("Item_In_Hand")[0]);
        }
        
        
    }
}
