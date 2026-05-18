using UnityEngine;

public class MainmenuScript : MonoBehaviour
{

    //loads the main game scene upon pressing the start button
   public void StartGame()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("Game");
    }


    //closes application
    public void QuitGame()
    {
        Debug.Log("Pretend it closed the game");
        Application.Quit();
    }

}
