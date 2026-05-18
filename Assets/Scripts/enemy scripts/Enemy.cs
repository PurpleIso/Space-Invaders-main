using UnityEngine;

public class Enemy : MonoBehaviour
{
    public EnemyWaveSyst waveSystem;
    private bool dead = false;
    public static int points = 0;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (dead) return;


        //check for bullet collision, if bullet, destroy bullet & enemy, notifies wave syst. v adds a point whenever an enemy is killed
        if (other.CompareTag("Bullet"))
        {
            dead = true;
            Destroy(other.gameObject);
            waveSystem.EnemyKilled();
            Destroy(gameObject);
            addPoints(1);
            return;
        }


        //if the enemies hit the floor, "end" the game (freezes time & debuglogs "Game over"
        if (other.CompareTag("Gameover"))
        {
            EndGame();
        }
    }

    private void EndGame()
    {
        Debug.Log("Game over");
        Time.timeScale = 0f;
    }

    private void addPoints(int amount)
    {
        points += amount;
    }
    
}
//notes for self
//hey jackass. dont delete the dead bool again.
//hehe dead bool. Like deadpool? get it. funny