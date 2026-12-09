using UnityEngine;
using TMPro;

public class PlayerInteract : MonoBehaviour
{
    public float interactRange = 3.5f;
    public TextMeshProUGUI promptText;

    void Update()
    {
        if (!PlayerMovement.canMove || PuzzleManager.closedThisFrame)
        {
            if (promptText != null) promptText.text = "";
            return;
        }

        Ray ray = new Ray(transform.position, transform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, interactRange))
        {
            InteractableObject item = hit.collider.GetComponentInParent<InteractableObject>();
            if (item != null)
            {
                if (promptText != null) promptText.text = item.promptMessage;

                if (Input.GetKeyDown(KeyCode.E))
                    item.Interact();
                return;
            }
        }

        if (promptText != null) promptText.text = "";
    }
}