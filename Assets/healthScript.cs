using TMPro;
using UnityEngine;

public class healthScript : MonoBehaviour
{
    public GameObject player;
    private float currentHp;
    public TMP_Text tMP_Text;
    public GameObject restart;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHp = player.GetComponent<player1_Script>().Hp;
        tMP_Text.text = $"{player.name} Hp: {currentHp}";

    }

    // Update is called once per frame
    void Update()
    {
        float Hp = player.GetComponent<player1_Script>().Hp;
        if(currentHp != Hp)
        {
            currentHp = Hp;
            tMP_Text.text = $"{player.name} Hp: {currentHp}";
        }
        if(Hp <= 0)
        {
            restart.SetActive(true);
        }
    }
}
