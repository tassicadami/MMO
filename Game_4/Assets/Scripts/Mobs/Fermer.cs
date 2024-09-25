using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Fermer : MonoBehaviour
{
    public Data data;
    public float HP;
    public float MaxHP;
    public float Damage;
    public Attack Attack;
    public SpriteRenderer hpSpriteRenderer;

    void Start()
    {
        GetComponent<Animator>().SetBool("Walk", true);
        GetComponent<Animator>().SetBool("Attack", false);
        HP =data.fermer.HP;
        MaxHP=data.fermer.MaxHP;
        Damage = data.fermer.Damage;
        Attack.Damage = Damage;
    }
    void Update()
    {
        hpSpriteRenderer.size = new Vector2( HP / MaxHP, 1f);
        
    }
    

    
}
