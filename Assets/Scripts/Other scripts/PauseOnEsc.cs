using UnityEngine;

public class PauseOnEsc : MonoBehaviour
{
    bool paused;

    void Update()

    {
        //when escape key is pressed, stops time.
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            paused = !paused;
            Time.timeScale = paused ? 0f : 1f;
        }

    }
}
