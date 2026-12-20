using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class restartScript : MonoBehaviour
{
    public player1_Script player1;
    public player1_Script player2;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameObject.SetActive(false);



    }

    // Update is called once per frame
    void Update()
    {
        if(player1.Hp <= 0 || player2.Hp <= 0)
        {
                        Time.timeScale = 0;

            gameObject.SetActive(true);
        }
    }
public void OnButtonClicked()
{
    Time.timeScale = 1f;
    SceneManager.LoadScene(SceneManager.GetActiveScene().name);
}



        
    
    
}
