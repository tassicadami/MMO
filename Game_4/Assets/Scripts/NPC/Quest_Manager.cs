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
        }
    }
    public void AddQuest()
    {
        button.SetActive(false);
        newQuest.questStatus = (QuestStatus)1;
        data.Quests.Add(newQuest);
    }
    /*public void CompleteObjective(string objective)
    {
        if (newQuest.objectives.Contains(objective))
        {
            newQuest.objectives.Remove(objective);
            if (newQuest.objectives.Count == 0)
            {
                newQuest.CompleteQuest();
                Debug.Log($" вест '{newQuest.questName}' завершен!");
            }
        }
    }*/
}
