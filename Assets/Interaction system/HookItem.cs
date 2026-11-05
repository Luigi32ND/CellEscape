using UnityEngine;

public class HookItem : MonoBehaviour, IInteractable
{
    [SerializeField] private bool _hook;
    [SerializeField] private string _Num;
    public string Num => _Num;
    private string _prompt;
    public string InteractionPrompt => _prompt;
  
    [SerializeField] public string _promptsuccess;
    [SerializeField] public string _promptfailure;

    public bool Interact(Interactor interactor)
    {
        Debug.Log("Gained Hook");
        return true;
    }
    public bool Hook()
    {
        if (_hook == true)
        {
            Debug.Log("Obtained Hook");
            _prompt = _promptsuccess;


            return true;
        }
        else
            _prompt = _promptfailure;
            return false;
    }

}