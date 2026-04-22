using UnityEngine;

public class Pause : MonoBehaviour
{
    public GameObject container; 

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            container.SetActive(true);
        Time.timeScale = 0;

    }
  }
    public void ResumeButton()
    {
        container.SetActive(false);
        Time.timeScale = 1;
    }
    public void MainMenu()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
    }
}
