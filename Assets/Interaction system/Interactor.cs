using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine.InputSystem;

public class Interactor : MonoBehaviour
{

    [SerializeField] private Transform _interactionPoint;
    [SerializeField] private float _interactionPointRadius = 0.5f;
    [SerializeField] private float _capsuleHeight = 1.5f;
    private float _TextTime = 0.5f;
    [SerializeField] private LayerMask _interactableMask;
    [SerializeField] private Interaction_Prompt_UI _interactionPromptUI;

    private readonly Collider[] _colliders = new Collider[3];
    [SerializeField] private int _numFound;
    [SerializeField] private bool _hasHook;
    [SerializeField] private bool _hasKey;

  

    private IInteractable _interactable; 

    private void Update()
    {
        
        Vector3 point0 = _interactionPoint.position + Vector3.up * (_capsuleHeight * 0.5f - _interactionPointRadius);
        Vector3 point1 = _interactionPoint.position - Vector3.up * (_capsuleHeight * 0.5f - _interactionPointRadius);

        _numFound = Physics.OverlapCapsuleNonAlloc(
                    point0,
                    point1,
                    _interactionPointRadius,
                    _colliders,
                    _interactableMask
                );

        if (_numFound > 0)
        {
            _interactable = _colliders[0].GetComponent<IInteractable>();

            if (_interactable != null)
            {
                if (!_interactionPromptUI.IsDisplayed) _interactionPromptUI.SetUp(_interactable.InteractionPrompt);

                if (Keyboard.current.eKey.wasPressedThisFrame)
                {
                    _interactable.Interact(this);

                    Debug.Log(_colliders[0].gameObject.name);

                    if (_colliders[0].GetComponent<HookItem>().Hook() == true)
                    {
                        _hasHook = true;
                        _interactionPromptUI.SetUp(_colliders[0].GetComponent<HookItem>().InteractionPrompt);
                    }
                    else if (_colliders[0].GetComponent<HookItem>().Hook() == false)
                    {
                        _hasHook = false;
                        _interactionPromptUI.SetUp(_colliders[0].GetComponent<HookItem>().InteractionPrompt);
                    }
                    else
                    {
                        _hasHook = false;
                        _interactionPromptUI.SetUp(_colliders[0].GetComponent<HookItem>().InteractionPrompt);
                    }
                }
                while (_hasHook == true)
                {

                    if (!_interactionPromptUI.IsDisplayed) _interactionPromptUI.SetUp(_interactable.InteractionPrompt);
                    if (Keyboard.current.eKey.wasPressedThisFrame)
                    {
                        if (_hasHook == true && _colliders[0].GetComponent<Key>().HasKey() == true)
                        {
                            _colliders[0].GetComponent<Key>().HasKey();
                            _interactionPromptUI.SetUp(_colliders[0].GetComponent<Key>().InteractionPrompt);
                            _hasKey = true;
                            _hasHook = false;
                        }
                        else if (_hasHook == false || _colliders[0].GetComponent<Key>().HasKey() == false)
                        {
                            _hasKey = false;
                            _interactionPromptUI.SetUp(_colliders[0].GetComponent<Key>().InteractionPrompt);
                        }
                        else
                        {
                            _hasKey = false;
                            _interactionPromptUI.SetUp(_colliders[0].GetComponent<Key>().InteractionPrompt);
                        }
                    }
                }
            }
        }
        else
        {
            if (_interactable != null) _interactable = null;
            if (_interactionPromptUI.IsDisplayed) _interactionPromptUI.Close();
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;

        // Draw the same capsule that is used for detection
        Vector3 point0 = _interactionPoint.position + Vector3.up * (_capsuleHeight * 0.5f - _interactionPointRadius);
        Vector3 point1 = _interactionPoint.position - Vector3.up * (_capsuleHeight * 0.5f - _interactionPointRadius);

        // Unity has no built-in DrawWireCapsule, so we approximate it
        DrawWireCapsule(point0, point1, _interactionPointRadius);
    }

    // Helper to visualize a capsule in the Scene view
    private void DrawWireCapsule(Vector3 p0, Vector3 p1, float radius)
    {
        // Direction of the capsule
        Vector3 up = (p1 - p0).normalized;
        if (up == Vector3.zero) up = Vector3.up;

        Vector3 right = Vector3.Cross(up, Vector3.forward).normalized;
        if (right == Vector3.zero) right = Vector3.Cross(up, Vector3.right).normalized;
        Vector3 forward = Vector3.Cross(right, up).normalized;

        // Draw the two hemispheres (as wire spheres)
        Gizmos.DrawWireSphere(p0, radius);
        Gizmos.DrawWireSphere(p1, radius);

        // Draw the four connecting lines
        Gizmos.DrawLine(p0 + right * radius, p1 + right * radius);
        Gizmos.DrawLine(p0 - right * radius, p1 - right * radius);
        Gizmos.DrawLine(p0 + forward * radius, p1 + forward * radius);
        Gizmos.DrawLine(p0 - forward * radius, p1 - forward * radius);
    }
}