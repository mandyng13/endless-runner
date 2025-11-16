using UnityEngine;

public class HeartFloat : MonoBehaviour
{
    public float floatAmplitude = 0.05f; 
    public float floatSpeed = 2f;       

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        float yOffset = Mathf.Sin(Time.time * floatSpeed) * floatAmplitude;
        transform.position = new Vector3(startPos.x, startPos.y + yOffset, startPos.z);
    }
}
