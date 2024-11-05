using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Quest_Manager : MonoBehaviour
{
    public Data data;
    public Quests newQuest;
    public GameObject button;
    public Text UIDescriptionQuest;
    public Text UINameQuest;

    public void AddDescriptionAndNameQuest()
    {
        button.SetActive(false);
        UIDescriptionQuest.text = newQuest.questDescription;
        UINameQuest.text = newQuest.questName;
        if (newQuest.questStatus == (QuestStatus)0)
        {
            button.SetActive(true);
            button.GetComponent<Button>().onClick.RemoveAllListeners();
            button.GetComponent<Button>().onClick.AddListener(() =>
            {
                AddQuest();
            }
            );
        } else if (newQuest.questType == (QuestType)2 && newQuest.questStatus == (QuestStatus)1 ) { 
            button.SetActive(true);
            button.GetComponent<Button>().onClick.RemoveAllListeners();
            button.GetComponent<Button>().onClick.AddListener(() =>
            {
                data.questController.FindAndGiveQuest(newQuest.findItems);
                button.SetActive(false);
            }
            );
        }
    }
    public void AddQuest()
    {
        button.SetActive(false);
        newQuest.questStatus = (QuestStatus)1;
        data.Quests.Add(newQuest);
    }
    
}
