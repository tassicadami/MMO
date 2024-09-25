using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Shop : MonoBehaviour
{
    public GameObject[] items;
    public int[] countItems;
    public int[] priceItems;
    public int allItem = 0;
    public Data data;
    

    public void GetItem(GameObject item)
    {
        for(allItem=0; allItem < data.AllItems.Length; allItem++)
        {
            if (data.AllItems[allItem].Reference == item)
            {
                break;
            }
        }
        if (ItemTrue(item) == true)
        {
            foreach (GameObject itemSlot in data.inventoryItemSlots)
            {
                if (itemSlot.GetComponent<ItemSlot>().item == item)
                {
                    if (itemSlot.GetComponent<ItemSlot>().stack < data.AllItems[allItem].MaxStack)
                    {
                        itemSlot.GetComponent<ItemSlot>().stack++;
                        SetSprite(itemSlot,allItem);
                        break;

                    }
                    else
                    {
                        foreach (GameObject itemSlot_ in data.inventoryItemSlots)
                        {
                            if (itemSlot_.GetComponent<ItemSlot>().item == null)
                            {
                                itemSlot_.GetComponent<ItemSlot>().item = item;
                                itemSlot_.GetComponent<ItemSlot>().stack++;
                                SetSprite(itemSlot_, allItem);
                                break;
                            }
                        }
                        break;
                    }
                }
            }
        }
        else
        {
            foreach (GameObject itemSlot in data.inventoryItemSlots)
            {
                if (itemSlot.GetComponent<ItemSlot>().item == null)
                {
                    itemSlot.GetComponent<ItemSlot>().item = item;
                    itemSlot.GetComponent<ItemSlot>().stack++;
                    SetSprite(itemSlot, allItem);
                    break;
                }
            }
        }
        
        
    }
    
    public void SetSprite(GameObject itemSlot,int AllItem)
    {
        allItem = AllItem;
        foreach (Image itemSprite in itemSlot.GetComponentsInChildren<Image>())
        {
            if (itemSprite.name == "Item")
            {
                itemSprite.enabled=true;
                itemSprite.sprite = data.AllItems[allItem].Sprite;
            }
        }
    }

    public bool ItemTrue(GameObject item)
    {
        foreach (GameObject itemSlot in data.inventoryItemSlots)
        {
            if (itemSlot.GetComponent<ItemSlot>().item == item)
            {
                return true;
                
            }
        }
        return false;
    }
}
