using UnityEngine;
using System.Collections;

public class RayCastDebug : MonoBehaviour
{
    public Camera _camera;

    public float weaponRange = 50f;

    void Start()
    {
    }


    void Update()
    {
        Vector3 lineOrigin = _camera.ViewportToWorldPoint(new Vector3(0.5f, 0.5f, 0.0f));
        Debug.DrawRay(lineOrigin, _camera.transform.forward * weaponRange, Color.green);
    }
}