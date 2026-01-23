using UnityEngine;

public class BallBehaviour : MonoBehaviour
{
    public float XRotation = 0F;
    public float YRotation = 1F;
    public float ZRotation = 0F;
    public float DegreesPerSecond = 180F;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        var axis = new Vector3(XRotation, YRotation, ZRotation);
        transform.RotateAround(Vector3.zero,axis, DegreesPerSecond * Time.deltaTime);
        Debug.DrawRay(Vector3.zero, axis, Color.blue, .5f);
    }
}
