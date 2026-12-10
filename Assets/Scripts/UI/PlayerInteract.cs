using UnityEngine;
using UnityEngine.Events;

public class PlayerInteract : MonoBehaviour
{
    [Header("raycast")]
    [SerializeField] private Camera raycastCamera;
    [SerializeField] private float interactDistance = 3f;
    [SerializeField] private LayerMask interactableMask = ~0;

    private Interactable currentInteractable;

    private void Awake()
    {
        if (raycastCamera == null)
            raycastCamera = Camera.main;
    }

    private void ClearCurrentInteractable()
    {
        if (currentInteractable != null)
        {
            currentInteractable.HideAction();
            currentInteractable = null;
        }
    }

    private void OnDisable()
    {
        ClearCurrentInteractable();
    }

    private void CheckInteractable()
    {
        if (raycastCamera == null)
        {
            ClearCurrentInteractable();
            return;
        }

        Ray ray = new Ray(raycastCamera.transform.position, raycastCamera.transform.forward);
        Interactable hitInteractable = null;

        if (Physics.Raycast(ray, out RaycastHit hit, interactDistance, interactableMask, QueryTriggerInteraction.Ignore))
            hitInteractable = hit.collider.GetComponentInParent<Interactable>();

        if (hitInteractable == currentInteractable)
            return;

        if (currentInteractable != null)
            currentInteractable.HideAction();

        currentInteractable = hitInteractable;

        if (currentInteractable != null)
            currentInteractable.ShowAction();
    }

    // Update is called once per frame
    private void Update()
    {
        CheckInteractable();
    }
}
