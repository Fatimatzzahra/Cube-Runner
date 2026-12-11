using UnityEngine;

public class MainCamera : MonoBehaviour
{
    public GameObject Player;
    public GameObject Camera;
    public Vector3 Offset;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void LateUpdate()
    {
        Camera.transform.position = Player.transform.position + Offset;
    }
}
