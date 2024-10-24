using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Quest_Manager : MonoBehaviour
{
    public Data data;
    public Quests newQuest;
    public GameObject button;

    public void AddQuest()
    {
        button.SetActive(false);
        data.Quests.Add(newQuest);
    }
    public void CompleteObjective(Quests quest, string objective)
    {
        if (quest.objectives.Contains(objective))
        {
            quest.objectives.Remove(objective);
            if (quest.objectives.Count == 0)
            {
                quest.CompleteQuest();
                Debug.Log($" вест '{quest.questName}' завершен!");
            }
        }
    }
}
