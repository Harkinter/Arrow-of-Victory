using UnityEngine;

public class NullRotate : MonoBehaviour
{
    void Start()
    {
        Quaternion lr = transform.localRotation;
        transform.rotation.Set(-lr.x, -lr.y, -lr.z, -lr.w);
    }
}
