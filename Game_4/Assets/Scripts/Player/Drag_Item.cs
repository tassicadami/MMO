using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Drag_Item : MonoBehaviour
{
    public GameObject draggingItem;
    public GameObject draggingSlot;
    public Data data;


    public void MoveAndReplaceItem()
    {
        if (draggingItem.GetComponent<ItemSlot>().item == null)
        {
            if (gameObject.GetComponentInParent<ItemSlot>().item != null)
            {
                MoveItem();
            }
        }
        else
        {
            if (gameObject.GetComponentInParent<ItemSlot>().item == null)
            {
                ReplaceItemVoid();
            }
            else
            {
                ReplaceItemNoVoid();
            }
        }


    }
    private void MoveItem()
    {
        draggingItem.GetComponent<ItemSlot>().draggingSlot = gameObject.transform.parent.gameObject;
        draggingItem.GetComponent<ItemSlot>().item = gameObject.GetComponentInParent<ItemSlot>().item;
        draggingItem.GetComponent<ItemSlot>().stack = gameObject.GetComponentInParent<ItemSlot>().stack;
        gameObject.transform.parent.GetChild(1).GetComponent<Image>().color = new Color(1, 1, 1, 1);
        gameObject.transform.parent.GetChild(2).GetComponent<Image>().sprite = null;
        gameObject.transform.parent.GetChild(2).GetComponent<Image>().enabled = false;
        gameObject.GetComponentInParent<ItemSlot>().item = null;
        gameObject.GetComponentInParent<ItemSlot>().stack = 0;
    }
    private void ReplaceItemVoid()
    {
        gameObject.GetComponentInParent<ItemSlot>().item = draggingItem.GetComponent<ItemSlot>().item;
        gameObject.GetComponentInParent<ItemSlot>().stack = draggingItem.GetComponent<ItemSlot>().stack;
        draggingItem.GetComponent<ItemSlot>().draggingSlot.transform.GetChild(1).GetComponent<Image>().color = new Color(0.9396226f, 0.4938552f, 0.1755143f, 1);
        gameObject.transform.parent.GetChild(2).GetComponent<Image>().sprite = data.AllItems[draggingItem.GetComponent<ItemSlot>().item.GetComponent<ItemInGame>().ID].Sprite;
        gameObject.transform.parent.GetChild(2).GetComponent<Image>().enabled = true;
        draggingItem.GetComponent<ItemSlot>().draggingSlot = null;
        draggingItem.GetComponent<ItemSlot>().item = null;
        draggingItem.GetComponent<ItemSlot>().stack = 0;
    }
    private void ReplaceItemNoVoid()
    {
        draggingItem.GetComponent<ItemSlot>().draggingSlot.GetComponent<ItemSlot>().item = gameObject.GetComponentInParent<ItemSlot>().item;
        draggingItem.GetComponent<ItemSlot>().draggingSlot.GetComponent<ItemSlot>().stack = gameObject.GetComponentInParent<ItemSlot>().stack;
        draggingItem.GetComponent<ItemSlot>().draggingSlot.transform.GetChild(2).GetComponent<Image>().sprite = data.AllItems[gameObject.GetComponentInParent<ItemSlot>().item.GetComponent<ItemInGame>().ID].Sprite;
        draggingItem.GetComponent<ItemSlot>().draggingSlot.transform.GetChild(2).GetComponent<Image>().enabled = true;
        gameObject.GetComponentInParent<ItemSlot>().item = draggingItem.GetComponent<ItemSlot>().item;
        gameObject.GetComponentInParent<ItemSlot>().stack = draggingItem.GetComponent<ItemSlot>().stack;
        draggingItem.GetComponent<ItemSlot>().draggingSlot.transform.GetChild(1).GetComponent<Image>().color = new Color(0.9396226f, 0.4938552f, 0.1755143f, 1);
        gameObject.transform.parent.GetChild(2).GetComponent<Image>().sprite = data.AllItems[draggingItem.GetComponent<ItemSlot>().item.GetComponent<ItemInGame>().ID].Sprite;
        gameObject.transform.parent.GetChild(2).GetComponent<Image>().enabled = true;
        draggingItem.GetComponent<ItemSlot>().draggingSlot = null;
        draggingItem.GetComponent<ItemSlot>().item = null;
        draggingItem.GetComponent<ItemSlot>().stack = 0;
    }
}
