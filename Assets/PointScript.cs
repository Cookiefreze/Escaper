using System.Drawing;
using UnityEngine;
using TMPro;
public class PointScript : MonoBehaviour
{
    public TMP_Text tMP_Text;
    public float point=0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
       tMP_Text.text = $"points: {point}"; 
    }
}
