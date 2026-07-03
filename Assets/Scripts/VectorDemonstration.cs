using UnityEngine;

public class VectorDemonstration : MonoBehaviour
{
    public Transform cube1;
    public Transform cube2;

    public float distance;
    public float AngleBetween;
    public float Difference;
    public Vector3 cross;


    // Update is called once per frame
    void Update()
    {
        distance = Vector3.Distance(cube1.position, cube2.position);
        
        AngleBetween = Vector3.Angle(cube1.forward, cube2.position);


        Difference = Vector3.Dot(cube1.forward, cube2.forward);

        cross = Vector3.Cross(cube1.position, cube2.position);
    }
}
