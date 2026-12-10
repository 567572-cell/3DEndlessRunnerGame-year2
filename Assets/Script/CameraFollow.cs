using UnityEngine;


public class CameraFollow : MonoBehaviour
{
    public Transform player;                          
    public Vector3 offset = new Vector3(0f, 5f, -7f); 
    public float sideSmoothness = 6f;                 
    public float heightSmoothness = 6f;               
    public bool followSideways = true;               

    void LateUpdate()
    {
        if (player == null) return;

        Vector3 target = player.position + offset;
        Vector3 newPosition = transform.position;

        if (followSideways)
            newPosition.x = Mathf.Lerp(newPosition.x, target.x, sideSmoothness * Time.deltaTime);
        else
            newPosition.x = offset.x;

        newPosition.y = Mathf.Lerp(newPosition.y, target.y, heightSmoothness * Time.deltaTime);
        newPosition.z = target.z; 

        transform.position = newPosition;
    }
}

