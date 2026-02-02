using UnityEngine;

public class WoodenWheelRotation : MonoBehaviour
{
    public float XRotation = 0F;
    public float YRotation = 0F;
    public float ZRotation = 1F;
    public float DegreesPerSecond = 90F;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        var axis = new Vector3(XRotation, YRotation, ZRotation);
        transform.Rotate(axis, DegreesPerSecond * Time.deltaTime);

    }
}
