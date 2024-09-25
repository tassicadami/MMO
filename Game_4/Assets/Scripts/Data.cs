using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Data : MonoBehaviour
{

    private void Start()
    {
        int i=0;
        inventorySlots_.SetActive(true);
        foreach(GameObject itemSlot in GameObject.FindGameObjectsWithTag("Inventory_Slot"))
        {
            inventoryItemSlots[i] = itemSlot;
            i++;
        }
        inventorySlots_.SetActive(false);
    }

    private void Update()
    {
        if (playerHP <= 0)
        {
            Destroy(player.gameObject);
        }
        
    }

    //Player

    public GameObject inventorySlots_;
    public GameObject player;
    public float playerSpeed = 10f;
    public float playerJumpForce = 10f;
    public float playerMaxHP = 100f;
    public float playerHP = 85f;
    public int playerMoney = 0;
    public GameObject[] inventoryItemSlots;
    

    //Camera

    public float cameraSpeed = 5f;
    public float cameraWheelSpeed = 300f;

    //////Items
    public Item[] AllItems;
    ////Weapons
    //Sword
    
    public float swordDamage=30f;

    //Mobs
    
    public Mobs fermer;
    
    
    

}
