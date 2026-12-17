using UnityEngine;

public class MoonVisual : MonoBehaviour
{
    [SerializeField] public Light moonLight;
    [SerializeField] public Transform cam;
    [SerializeField] public float distance = 800f;
    [SerializeField] public float angularSize = 6f;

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