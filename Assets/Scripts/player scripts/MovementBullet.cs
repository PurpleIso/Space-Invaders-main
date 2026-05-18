using UnityEngine;

public class MovementBullet : MonoBehaviour
{
    //shoots the bullet upwards. speed can differ due to fps. i thinbk. i have only tried this on a good computer. pray for my laptop
    public float speed = 10f;
    void Update()
    {
        transform.Translate(Vector2.up * speed * Time.deltaTime);
    }

    private void OnBecameInvisible()
    {
        Destroy(gameObject);
    }
}
    