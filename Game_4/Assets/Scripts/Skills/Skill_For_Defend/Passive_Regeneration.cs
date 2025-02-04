using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Passive_Regeneration : MonoBehaviour
{
    public Skill parameters;
    public int HPToRegen;
    public Data data;
    public float nextActionTime;
    public float period;

    public bool TimePassed()
    {
        if (Time.time > nextActionTime)
        {
            Debug.Log(Time.time);
            Debug.Log(nextActionTime);
            nextActionTime +=period;
            return true;
        }
        return false;
    }
    private void Update()
    {
        if (parameters.isOpen == true)
        {
            if (TimePassed())
            {
                Regeneration();
            }
        }
            
    }

    public void Regeneration()
    {
        
       data.player.HP += HPToRegen;
        
    }
    public void OpenSkill()
    {
        if (data.player.skillPoint >= parameters.skillPointToOpen&&parameters.isOpen==false)
        {
            data.player.skillPoint -= parameters.skillPointToOpen;
            parameters.isOpen = true;
        }
        
    }
}
