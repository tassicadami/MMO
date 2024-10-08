using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HPBar : MonoBehaviour
{
    public Image healthBar;
    public Data data;
    public Text hpText;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        hpText.text = data.player.HP+"HP/"+Math.Round(healthBar.fillAmount*100,2)+"%";
        healthBar.fillAmount = data.player.HP / data.player.MaxHP;
    }
}
