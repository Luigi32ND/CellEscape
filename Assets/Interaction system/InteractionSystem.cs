using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class InteractionSystem : MonoBehaviour
{
    public enum RequiredItem { None, Hook, Key }

    public enum ObjectType
    {
        Other,
        HookPickup,
        KeyPickup,
        Drawer,
        Box,
        Hole,
        Door
    }

    [Header("Player Settings")]
    [SerializeField] private bool isPlayer;
    [SerializeField] private bool hasHook;
    [SerializeField] private bool hasKey;
    [SerializeField] private Transform interactionPoint;
    [SerializeField] private float interactionRadius = 0.5f;
    [SerializeField] private float capsuleHeight = 1.5f;
    [SerializeField] private LayerMask interactableMask;

    [Header("Interaction Prompt UI (Player only)")]
    [SerializeField] private GameObject promptPanel;
    [SerializeField] private TextMeshProUGUI promptText;

    [Header("Interaction Audio (Player only)")]
    [SerializeField] private AudioSource interactionAudioSource;
    [SerializeField] private AudioClip interactionSound;

    [Header("Interactable Object Settings")]
    [SerializeField] private ObjectType objectType = ObjectType.Other;
    [SerializeField] private RequiredItem requiredItem = RequiredItem.None;
    [SerializeField] private string objectNumber;
    [SerializeField] private string interactionPrompt = "Press E to interact";
    [SerializeField] private string successPrompt = "Success";
    [SerializeField] private string failurePrompt = "You need the required item";

    [Tooltip("Optional: assign the root GameObject of the door to remove. " +
             "If empty, the GameObject holding this script is removed.")]
    [SerializeField] private GameObject doorObjectToDestroy;

    [Header("Pickup State (pickup objects only)")]
    [SerializeField] private bool alreadyCollected;

    private readonly Collider[] detectedColliders = new Collider[16];
    private InteractionSystem currentTarget;
    private Camera mainCamera;
    private Coroutine promptSequence;
    private bool showingTimedPrompt;

    public string Num => objectNumber;
    public string InteractionPrompt => interactionPrompt;

    private void Start()
    {
        if (!isPlayer)
            return;

        mainCamera = Camera.main;
        if (promptPanel != null)
            promptPanel.SetActive(false);
    }

    private void Update()
    {
        if (!isPlayer || interactionPoint == null)
            return;

        FindTarget();

        if (!showingTimedPrompt &&
            currentTarget != null &&
            Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (interactionAudioSource != null && interactionSound != null)
                interactionAudioSource.PlayOneShot(interactionSound);

            InteractWithTarget();
        }
    }

    private void FindTarget()
    {
        Vector3 point0 = interactionPoint.position +
                         Vector3.up * (capsuleHeight * 0.5f - interactionRadius);
        Vector3 point1 = interactionPoint.position -
                         Vector3.up * (capsuleHeight * 0.5f - interactionRadius);

        int count = Physics.OverlapCapsuleNonAlloc(
            point0, point1, interactionRadius, detectedColliders, interactableMask);

        currentTarget = null;

        for (int i = 0; i < count; i++)
        {
            Collider detected = detectedColliders[i];
            if (detected == null)
                continue;

            InteractionSystem candidate =
                detected.GetComponentInParent<InteractionSystem>();

            if (candidate != null && !candidate.isPlayer)
            {
                currentTarget = candidate;
                break;
            }
        }

        if (showingTimedPrompt)
            return;

        if (currentTarget != null)
        {
            if (currentTarget.IsPickupType() && currentTarget.alreadyCollected)
                SetPrompt("Already collected", true);
            else
                SetPrompt(
                    HasRequiredItem(currentTarget)
                        ? currentTarget.interactionPrompt
                        : currentTarget.failurePrompt,
                    true);
        }
        else
        {
            SetPrompt(string.Empty, false);
        }
    }

    private bool IsPickupType()
    {
        return objectType == ObjectType.HookPickup ||
               objectType == ObjectType.KeyPickup;
    }

    private bool HasRequiredItem(InteractionSystem target)
    {
        switch (target.requiredItem)
        {
            case RequiredItem.Hook: return hasHook;
            case RequiredItem.Key: return hasKey;
            default: return true;
        }
    }

    private void InteractWithTarget()
    {
        if (currentTarget == null)
            return;

        InteractionSystem target = currentTarget;

       
        if (target.IsPickupType() && target.alreadyCollected)
        {
            SetPrompt("Already collected", true);
            return;
        }

        if (!HasRequiredItem(target))
        {
            SetPrompt(target.failurePrompt, true);
            return;
        }

        switch (target.objectType)
        {
            case ObjectType.HookPickup:
                hasHook = true;
                target.alreadyCollected = true;
                currentTarget = null;

        
                StartPromptSequence(target.successPrompt, 1.5f);
                return;

            case ObjectType.KeyPickup:
                
                hasKey = true;
                hasHook = false;
                target.alreadyCollected = true;
                currentTarget = null;

                StartPromptSequence(
                    target.successPrompt,
                    1f,
                    "The hook snapped",
                    1f);
                return;

            case ObjectType.Door:
      
                hasKey = false;
                currentTarget = null;

                GameObject doorToRemove = target.doorObjectToDestroy != null
                    ? target.doorObjectToDestroy
                    : target.gameObject;


                Collider[] doorColliders =
                    doorToRemove.GetComponentsInChildren<Collider>(true);

                foreach (Collider doorCollider in doorColliders)
                {
                    if (doorCollider != null)
                        doorCollider.enabled = false;
                }

                Destroy(doorToRemove);
                StartDoorPromptSequence();
                return;

            case ObjectType.Drawer:
                Debug.Log("Interacted with Drawer: " + target.gameObject.name);
                StartPromptSequence(target.successPrompt, 1.5f);
                return;

            case ObjectType.Box:
                Debug.Log("Interacted with Box: " + target.gameObject.name);
                StartPromptSequence(target.successPrompt, 1.5f);
                return;

            case ObjectType.Hole:
                Debug.Log("Interacted with Hole: " + target.gameObject.name);
                StartPromptSequence(target.successPrompt, 1.5f);
                return;

            default:
                Debug.Log("Interacted with: " + target.gameObject.name);
                break;
        }

    }

    private void StartDoorPromptSequence()
    {
        if (promptSequence != null)
            StopCoroutine(promptSequence);

        promptSequence = StartCoroutine(DoorPromptSequence());
    }

    private IEnumerator DoorPromptSequence()
    {
        showingTimedPrompt = true;
        SetPrompt(string.Empty, false);
        yield return new WaitForSeconds(1f);

        SetPrompt("The door opened and the key was used up", true);
        yield return new WaitForSeconds(1f);

        SetPrompt(string.Empty, false);
        showingTimedPrompt = false;
        promptSequence = null;
    }

    private void StartPromptSequence(
        string firstMessage,
        float firstDuration,
        string secondMessage = null,
        float secondDuration = 0f)
    {
        if (promptSequence != null)
            StopCoroutine(promptSequence);

        promptSequence = StartCoroutine(
            PromptSequence(firstMessage, firstDuration, secondMessage, secondDuration));
    }

    private IEnumerator PromptSequence(
        string firstMessage,
        float firstDuration,
        string secondMessage,
        float secondDuration)
    {
        showingTimedPrompt = true;
        SetPrompt(firstMessage, true);
        yield return new WaitForSeconds(firstDuration);

        if (!string.IsNullOrEmpty(secondMessage))
        {
            SetPrompt(secondMessage, true);
            yield return new WaitForSeconds(secondDuration);
        }

        SetPrompt(string.Empty, false);
        showingTimedPrompt = false;
        promptSequence = null;
    }

    private void SetPrompt(string message, bool visible)
    {
        if (promptPanel == null || promptText == null)
            return;

        promptText.text = message;
        promptPanel.SetActive(visible);
    }

    private void LateUpdate()
    {
        if (!isPlayer || promptPanel == null || !promptPanel.activeSelf)
            return;

        if (mainCamera == null)
            mainCamera = Camera.main;
        if (mainCamera == null)
            return;

        Transform cam = mainCamera.transform;
        Transform panel = promptPanel.transform;
        panel.LookAt(panel.position + cam.rotation * Vector3.forward,
                     cam.rotation * Vector3.up);
    }

    private void OnDrawGizmosSelected()
    {
        if (!isPlayer || interactionPoint == null)
            return;

        Vector3 point0 = interactionPoint.position +
                         Vector3.up * (capsuleHeight * 0.5f - interactionRadius);
        Vector3 point1 = interactionPoint.position -
                         Vector3.up * (capsuleHeight * 0.5f - interactionRadius);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(point0, interactionRadius);
        Gizmos.DrawWireSphere(point1, interactionRadius);
        Gizmos.DrawLine(point0 + Vector3.right * interactionRadius,
                        point1 + Vector3.right * interactionRadius);
        Gizmos.DrawLine(point0 - Vector3.right * interactionRadius,
                        point1 - Vector3.right * interactionRadius);
        Gizmos.DrawLine(point0 + Vector3.forward * interactionRadius,
                        point1 + Vector3.forward * interactionRadius);
        Gizmos.DrawLine(point0 - Vector3.forward * interactionRadius,
                        point1 - Vector3.forward * interactionRadius);
    }
}
