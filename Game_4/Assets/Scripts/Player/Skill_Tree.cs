using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Skill_Tree : MonoBehaviour
{
    public GameObject skills_Tree;
    public Stop_Game stop_Game;

    private void Update()
    {
        if (Input.GetKeyUp(KeyCode.I))
        {
            if (skills_Tree.activeSelf == true) 
            {
                stop_Game.ResumeGame();
                skills_Tree.SetActive(false);
            }
            else
            {
                stop_Game.PauseGame();
                skills_Tree.SetActive(true);
            }
            
        }
    }
}
