using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Shop_Manager : MonoBehaviour
{
    public Data data;
    public GameObject shop;
    public Button[] buttons;
    public GameObject[] images; 

    public void SetProduct()
    {
        
        for (int i = 0; i <= buttons.Length-1; i++)
        {
            
            buttons[i].onClick.AddListener(() => 
            {
                shop.GetComponent<Shop>().GetItem(shop.GetComponent<Shop>().items[i-1]);
            }
            );
            images[i].GetComponent<Image>().enabled = true;
            images[i].GetComponent<Image>().sprite = data.AllItems[shop.GetComponent<Shop>().items[i].GetComponent<ItemInGame>().ID].Sprite;
        }
        
    }
    
}
