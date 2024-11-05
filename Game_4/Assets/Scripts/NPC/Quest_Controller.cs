using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Quest_Controller : MonoBehaviour
{
    public Data data;

    public void KillingQuest(GameObject mob)
    {
        int countNULL = 0;
        foreach (Quests quest in data.Quests)
        {
            if (quest.questStatus != (QuestStatus)2)
            {
                if (quest.questType == (QuestType)4)
                {
                    for (int i = 0; i <= quest.killEntitys.Length - 1; i++)
                    {
                        if ((TypeMob)quest.killEntitys[i].GetComponent<Mob>().mobType == (TypeMob)mob.GetComponent<Mob>().mobType)
                        {
                            quest.amout[i] -= 1;
                            if (quest.amout[i] == 0)
                            {
                                quest.killEntitys[i] = null;
                            }
                        }
                    }
                    for (int i = 0;i<=quest.killEntitys.Length -1; i++)
                    {
                        if (quest.killEntitys[i] == null)
                        {
                            countNULL += 1;
                        }
                    }
                    if (countNULL == quest.killEntitys.Length)
                    {
                        quest.CompleteQuest();
                        data.player.CurrentExperience += quest.GiveExpierence;
                    }
                }

            }
        }
    }
    public void WalkingQuest(Collider walkPoint)
    {
        foreach (Quests quest in data.Quests)
        {
            if (quest.questStatus != (QuestStatus)2)
            {
                if ((QuestType)quest.questType == (QuestType)1)
                {
                    if (quest.toWalk.GetComponent<BoxCollider>() == walkPoint)
                    {
                        quest.toWalk = null;
                        quest.CompleteQuest();
                        data.player.CurrentExperience += quest.GiveExpierence;
                    }
                }
            }
        }
            
    }
    public void FindAndGiveQuest(GameObject[] foundItem)
    {
        int countNULL = 0;
        foreach (Quests quest in data.Quests)
        {
            if (quest.questStatus != (QuestStatus)2)
            {
                if (quest.questType == (QuestType)2)
                {
                    foreach (GameObject inventorySlot in data.inventoryItemSlots)
                    {
                        if (inventorySlot.GetComponent<ItemSlot>().item != null)
                        {
                            for (int i = 0; i <= quest.findItems.Length - 1; i++)
                            {
                                if (data.AllItems[inventorySlot.GetComponent<ItemSlot>().item.GetComponent<ItemInGame>().ID].
                                    Reference == data.AllItems[foundItem[i].GetComponent<ItemInGame>().ID].Reference)
                                {
                                    for (int j = 0; j <= quest.findItems.Length - 1; j++)
                                    {
                                        if (data.AllItems[quest.findItems[j].GetComponent<ItemInGame>().ID].
                                            Reference == data.AllItems[foundItem[j].GetComponent<ItemInGame>().ID].Reference)
                                        {
                                            quest.amout[j] -= 1;
                                            if (quest.amout[j] == 0)
                                            {
                                                quest.findItems[j] = null;
                                            }

                                        }
                                    }
                                    for (int j = 0; j <= quest.findItems.Length - 1; j++)
                                    {
                                        if (quest.findItems[j] == null)
                                        {
                                            countNULL += 1;
                                        }
                                    }
                                    if (countNULL == quest.findItems.Length)
                                    {
                                        quest.CompleteQuest();
                                        data.player.CurrentExperience += quest.GiveExpierence;
                                        break;
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
    }

}
