using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class NewMonoBehaviourScript : MonoBehaviour
{
    public GameObject pnlendgame;
    public Button btnrestart;
    public Sprite btnidle;
    public Sprite btnhover;
    public Sprite btnclick;
    public Text txtpoint;
    public int point;
        void Start()
    {
        Time.timeScale = 1;
        
    }

    public void getpoint()
    {
        point ++;
        txtpoint.text = "Point: " + point.ToString();
    }

    public void buttonhover()
    {
        btnrestart.GetComponent<Image>().sprite = btnhover;
    }
    public void buttonidle()
    {
        btnrestart.GetComponent<Image>().sprite = btnidle;
    }
    public void buttonclick()
    {
        btnrestart.GetComponent<Image>().sprite = btnclick;
        
        
    }
    public void Startgame()
    {
        SceneManager.LoadScene(0);
        pnlendgame.SetActive(false);
    }

    public void Endgame()
    {
        pnlendgame.SetActive(true);
        Time.timeScale = 0;
    }

    

    // Update is called once per frame
    void Update()
    {
        
    }
}
