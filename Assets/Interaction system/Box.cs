using UnityEngine;

public class Box : MonoBehaviour, IInteractable
{
    [SerializeField] private string _prompt;

    [SerializeField] private string _Num;

    public string InteractionPrompt => _prompt;

    public string Num => _Num;

    public bool Interact(Interactor interactor)
    {
        Debug.Log("Check Box");
        return true;
    }
}
