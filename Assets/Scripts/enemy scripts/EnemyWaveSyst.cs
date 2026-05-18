using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;

public class EnemyWaveSyst : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private int rows = 4;
    [SerializeField] private GameObject enemymotherPrefab;
    [SerializeField] private int columns = 8;
    [SerializeField] private float spacing = 1.2f;
    [SerializeField] private Transform enemyGroup;
    private int enemiesAlive;
    private bool spawning = false;
    private int totalKills = 0; 

    void Start()
    {
        //no weird scaling fuck you unity
        enemyGroup.localScale = Vector3.one;
        SpawnWave();
    }

    void SpawnWave()
    {
        //lock wave logic so enemykilled doesnt interfere with spawning
        spawning = true; 
        enemiesAlive = 0;

        //total width/height of the grid used to center the formation
        //formula for width is 8 - 1 x 1.2 = 8.4 if left unmodified
        //formula for height is 4 - 1 x 1.2 = 4.2 if left unmodified
        float width = (columns - 1) * spacing;
        float height = (rows - 1) * spacing;

        //middle row/column indexes for spawning a single enemymother
        //formula for midRow would be 4 / 2 = 2 if left unmodified
        //formula for midCol would be 8/ 2 = 4 if left unmodified
        int midRow = rows / 2;
        int midCol = columns / 2;
        bool motherSpawned = false;

        //spawns additional row if there are no more rows
        for (int currentRow = 0; currentRow < rows; currentRow++)
        {
            //same thing but with columns
            for (int col = 0; col < columns; col++)
            {
                //calculates the enemy packs position
                Vector2 localPos = new Vector2(
                    col * spacing - width / 2f,
                    currentRow * spacing - height / 2f
                );

                //spawns enemymother prefab as middle enemy, rest will all spawn as regular enemies
                GameObject prefabToSpawn = enemyPrefab;

                //if the mother has not spawned in yet, spawn the mother & set bool motherspawner to true to make sure only 1 spawens
                if (!motherSpawned && currentRow == midRow && col == midCol)
                {
                    prefabToSpawn = enemymotherPrefab;
                    motherSpawned = true;
                }

                //spawn enemy prefab as child at localpos
                GameObject spawned = Instantiate(
                    prefabToSpawn,
                    localPos,
                    Quaternion.identity,
                    enemyGroup.transform
                );

                //give the spawned enemy a reference to this wave system if it has the enemy script (all of them do) 
                Enemy e = spawned.GetComponent<Enemy>();
                if (e != null)
                {
                    //the enemy can call back to this wave system (EnemyKilled) when it dies
                    e.waveSystem = this;
                }

                //counts spawned enemy/mother
                enemiesAlive++; 
            }
        }


        //unlock wave logic
        spawning = false;
    }

    public void EnemyKilled()
    {
        //makes it so that when spawning is set to true, no 'unnessacery' enemies spawn. if copilot was good it would fix my spelling mistakes instead of trying to finish these comments for me
        if (spawning) return;

        //checks if total kills have reached 100. if they have, activates this if statement
        totalKills++;
        if (totalKills >= 100)
        {
            Debug.Log("You win!");

            //spawning = true acts as a guard to prevent more enemies from spawning, stops time aswell
            spawning = true;
            Time.timeScale = 0f;
            return;
        }

        enemiesAlive--;

        //checks if all enemies are dead, if they are, add a row & column, spawn new wave.
        if (enemiesAlive <= 0)
        {
            rows++;
            columns++;
            SpawnWave();
        }
    }
}
//notes to self:
//remember to set the enemy prefab tag to enemy-done
//make sure the enemy prefab has a collider2d set to istrigger & a rigidbody2d set to kinematic-done
//idunno i hope this is good enough

