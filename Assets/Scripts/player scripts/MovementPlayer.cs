using UnityEngine;

public class MovementPlayer : MonoBehaviour
{
    // serializefield so i can change it in the editor if these settings turn out shit
    [SerializeField] private float moveSpeed = 8f;

    void Update()
    {

        //moves player along the x axis 
        float inputX = Input.GetAxis("Horizontal");
        Vector3 pos = transform.position;
        pos.x += inputX * moveSpeed * Time.deltaTime;
        transform.position = pos;
    }
}

//notes to self:
//remember to only use inputx for any future unity2d project inputz does not work just remember your axises
//vector3 is used to keep the player on the z axis. idk why unity has a z axis in 2d its stupid
