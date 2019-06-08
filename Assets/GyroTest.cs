using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GyroTest : MonoBehaviour
{

    [SerializeField] Transform cube;

    private void Start()
    {
        Input.gyro.enabled = true;
        Input.compass.enabled = true;
    }

    void Update()
    {
        cube.rotation = Quaternion.Euler(Vector3.right * 90) * ToUnity(Input.gyro.attitude);
        Input.compass.enabled = true;

        print(cube.rotation.eulerAngles.y + ", " + Input.compass.trueHeading);
    }

    Quaternion ToUnity(Quaternion q)
    {
        return new Quaternion(q.x, q.y, -q.z, -q.w);
    }
}
