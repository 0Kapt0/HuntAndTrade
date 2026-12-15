using UnityEngine;

public class MoonVisual : MonoBehaviour
{
    public Light moonLight;
    public Transform cam;
    public float distance = 800f;
    public float angularSize = 6f;

    // Update is called once per frame
    private void LateUpdate()
    {
        if (moonLight == null || cam == null)
            return;

        Vector3 dirToMoon = -moonLight.transform.forward;
        transform.position = cam.position + dirToMoon * distance;

        float size = 2f * distance * Mathf.Tan(angularSize * 0.5f * Mathf.Deg2Rad);
        transform.localScale = Vector3.one * size;

        transform.LookAt(cam);
    }
}