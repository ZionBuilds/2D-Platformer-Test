using UnityEngine;
using System.Collections.Generic;
using TMPro;
public class GMscript : MonoBehaviour
{
    public int score;
    public TextMeshProUGUI actionText;
    public List<string> events;
    
    
    

    private bool endGame = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    void Update()
    {
        if(score == 5 && !endGame)
        {
            endGame = true;
            ActionLog(true);
            Application.Quit();
        }
    }

   

    public void ActionLog()
    {
        actionText.text = "";
        events.Add("The player defeated an enemy! Their score is now" + score + "\n" + "\n");

        foreach(string s in events)
        {
            actionText.text += s;
        }
    }

    public void ActionLog(bool won)
    {
        actionText.text = "";

        if(won == true)
        {
            events.Add("The player won! Their score is" + score + "\n");

        }

        else
        {
            events.Add("The player lost. Thier Score is" + score + "\n");

        }

        foreach(string s in events)
        {
            actionText.text += s;
        }
    }

    // Update is called once per frame
    
}
