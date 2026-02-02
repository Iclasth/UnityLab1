using UnityEngine;

public class BuckBallBehaviour : MonoBehaviour
{
    public float XRotation = 3F;
    public float YRotation = 2F;
    public float ZRotation = 5F;
    public float DegreesPerSecond = 180F;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        var axis = new Vector3(XRotation, YRotation, ZRotation);
        transform.RotateAround(Vector3.zero ,axis, DegreesPerSecond * Time.deltaTime);
    }
}
