using UnityEngine;

public class EnemyGroup : MonoBehaviour
{
    // Moves the enemy group horizontally and steps down upon hitting a wall
    public float speed = 2f;
    public float stepDown = 0.5f;

    private int direction = 1;


    void Update()
    {
        // Move the enemy group horizontally
        transform.Translate(Vector2.right * direction * speed * Time.deltaTime);
    }


    // Reverse direction and step down when hitting a wall
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Wall")) return;
        direction *= -1;
        transform.position += Vector3.down * stepDown;
    }
}
//notes for self:   
//walls absoletely need wall tag
//remember your istriggers!!!