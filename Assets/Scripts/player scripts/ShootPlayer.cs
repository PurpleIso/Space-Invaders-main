using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class ShootPlayer : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float fireRate = 0.1f;
    float nextFireTime = 0f;

    //shoots the bullet when "Fire1" (left mouse) is clicked
    void Update()
    {
        if (Input.GetButton("Fire1") && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }
    //instantiats the bullet prefab & its starting position (the player) & rotation (upwards ideally)
    void Shoot()
    {
        Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
    }
}

//notes for self
//fire1 is left ctrl or left mouse button by default in unity input settings
//time.time is the time since the game started
//nextfiretime is used to track when the player can fire next based on firerate
//firerate is in seconds between shot
//firepoint is an empyt gameobject that makes sure the bullet spawns at the correct position & rotation