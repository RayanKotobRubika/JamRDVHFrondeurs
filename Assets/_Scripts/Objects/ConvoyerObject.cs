using UnityEngine;

public class ConvoyerObject : MonoBehaviour, IInteractable
{
    public void Interact()
    {
        Debug.Log("Interact called on: " + gameObject.name);
    }
}
