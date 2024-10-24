using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
[System.Flags]
public enum QuestType : byte
{
    None = 0,
    walk = 1,//2^0
    find_give = 2,//2^1
    parent = 4,//2^2
    
}
public enum QuestStatus : byte
{
    
    notStarts = 0,
    inProgress = 1,//2^0
    completed = 2,//2^1
    failed = 4,//2^2
}
[System.Serializable]
public class Quests 
{
    public string questName;
    public string questDescription;
    public List<string> objectives;
    public QuestStatus questStatus;
    public QuestType questType;
    private Timer timer = null;
    private float timeLimit = -1;
    private float timeCurrent = -1;

    public Quests(string name, string desc, List<string> objs)
    {
        questName = name;
        questDescription = desc;
        objectives = objs;
        questStatus = (QuestStatus)1;
    }

    public void CompleteQuest()
    {
        questStatus = (QuestStatus)2;
    }
    public void FailedQuest()
    {
        questStatus = (QuestStatus)4;
    }




}
