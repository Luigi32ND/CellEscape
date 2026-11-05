using UnityEngine;

public interface IInteractable
{
    public string Num { get; }
    public string InteractionPrompt { get; }
    public bool Interact(Interactor interactor);

    
}
