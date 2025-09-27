using UnityEngine;

public class ConvoyerObject : MonoBehaviour, IInteractable
{
    public void Interact()
    {
        QTEHandler.Instance.StartQTE();
    }
}
