using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Test : MonoBehaviour
{
    public GameObject draggingItem;

    

    public void MoveAndRplaceItem()
    {
        if (draggingItem.GetComponent<ItemSlot>().item == null)
        {
            if (gameObject.GetComponentInParent<ItemSlot>().item != null)
            {
                draggingItem.GetComponent<ItemSlot>().item = gameObject.GetComponentInParent<ItemSlot>().item;
                gameObject.transform.parent.GetChild(1).GetComponent<Image>().color = new Color(255,255,255,1);
               
                
            }
        }
        else
        {
            if (gameObject.GetComponentInParent<ItemSlot>().item == null)
            {
                gameObject.GetComponentInParent<ItemSlot>().item = draggingItem.GetComponent<ItemSlot>().item;
                draggingItem.GetComponent<ItemSlot>().item = null;
                gameObject.transform.parent.GetChild(1).GetComponent<Image>().color = new Color(240, 126, 45, 1);

            }
        }
        
        
    }
    
}
