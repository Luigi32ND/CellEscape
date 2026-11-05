using UnityEngine;

public class Key : MonoBehaviour, IInteractable
{
    [SerializeField] private bool _key;
    [SerializeField] private string _Num;
    public string Num => _Num;
    private string _prompt;
    public string InteractionPrompt => _prompt;

    [SerializeField] public string _promptsuccess;
    [SerializeField] public string _promptfailure;

    public bool Interact(Interactor interactor)
    {
        Debug.Log("Gained Key");
        return true;
    }
    public bool HasKey()
    {

        if (_key == true)
        {
            Debug.Log("Obtained Key");
            _prompt = _promptsuccess;
             return true;
        }
        else
            _prompt = _promptfailure;
        return false;
    }
}

