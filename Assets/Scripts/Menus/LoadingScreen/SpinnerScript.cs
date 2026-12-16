using UnityEngine;

public class SpinnerScript : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 7f;
    void Update()
    {
        transform.Rotate(0f, 0f, -rotationSpeed);
    }
}
