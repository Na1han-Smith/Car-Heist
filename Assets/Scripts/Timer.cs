using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class Timer : MonoBehaviour
{
    public float TimeLeft = 5.0f;
    public Text timerUI;

    private void Start()
    {
        Countdowntimer();
    }

    void Update()
    {
        
    }
    void Countdowntimer()
    {
        if (TimeLeft > 0)
        {

            timerUI.text = ("Timer :" + TimeLeft);
            TimeLeft--;
            Invoke("Countdowntimer", 1.0f);
        }
        else
        {
            timerUI.text = ("Game over!");
            SceneManager.LoadScene("Gameover"); 
        }
    }

}
