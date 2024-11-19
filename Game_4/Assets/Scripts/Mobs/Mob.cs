using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Mob : MonoBehaviour
{
    public Data data;
    public float HP;
    public float MaxHP;
    public float Damage;
    public int GiveExpierence;
    public Attack Attack;
    public SpriteRenderer hpSpriteRenderer;
    public int mobType;
    void Start()
    {
        data = GameObject.Find("Data").GetComponent<Data>();
        GetComponent<Animator>().SetBool("Walk", true);
        GetComponent<Animator>().SetBool("Attack", false);
        HP =data.Mobs[mobType].HP;
        MaxHP=data.Mobs[mobType].MaxHP;
        Damage = data.Mobs[mobType].Damage;
        GiveExpierence = data.Mobs[mobType].GiveExpierence;
        Attack.Damage = Damage;
        
    }
    void Update()
    {
        hpSpriteRenderer.size = new Vector2( HP / MaxHP, 1f);
        
    }
    

    
}
