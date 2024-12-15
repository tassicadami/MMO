using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Stop_Game : MonoBehaviour
{
    public Data data;
    public void PauseResumeGame()
    {
        if (data.isPaused)
        {
            ResumeGame();
        }
        else
        {
            PauseGame();
        }
    }
    public void PauseGame()
    {
        Time.timeScale = 0f;
        data.isPaused = true;
        data.player_Model[0].SetActive(false);
        data.player_Model[1].SetActive(false);
        data.player_Model[2].GetComponent<Rotate_Camera>().enabled = false;
        // Pause all audio
        AudioListener.pause = true;
    }

    public void ResumeGame()
    {
        Time.timeScale = 1f;
        data.isPaused = false;
        data.player_Model[0].SetActive(true);
        data.player_Model[1].SetActive(true);
        data.player_Model[2].GetComponent<Rotate_Camera>().enabled = true;
        // Resume all audio
        AudioListener.pause = false;
    }
}
