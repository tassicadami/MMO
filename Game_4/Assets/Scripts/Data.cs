using System;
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
        if (player.HP <= 0)
        {
            Destroy(player.player.gameObject);
        }
        if (player.CurrentExperience>=player.ExperienceForNextLevel) 
        {
            player.CurrentExperience = player.CurrentExperience-player.ExperienceForNextLevel;
            player.ExperienceForNextLevel = (int)(player.ExperienceForNextLevel*1.2f);
            player.Level += 1;
            if(player.Level%10 == 0)
            {
                player.skillPoint += 9;
            }
            player.skillPoint += 1;
        }
    }
    //Game

    public bool isPaused;
    public Stop_Game stop_Game;
    public Skill_Tree skill_Tree;

    //Player

    public Player player;
    public GameObject inventorySlots_;
    public GameObject[] player_Model;
    public GameObject[] inventoryItemSlots;
    

    //Camera

    public float cameraSpeed = 5f;
    public float cameraWheelSpeed = 300f;

    //////Items
    public Item[] AllItems;
    ////Weapons
    //Sword
    
    public float swordDamage=30f;

    //Quest
    public List<Quests> Quests;
    public Quest_Controller questController;
    //Mobs
    
    public Mobs[] Mobs;
    
    
    
    

}
