using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.InputSystem;

public class RockLogic : MonoBehaviour
{
    private XRGrabInteractable grab;

    private Rigidbody rb;

    public Transform rightHandTransform;
    public Transform leftHandTransform;

    private Transform primaryHandHandle;

    public bool isInRightHanded, isInLeftHanded;

    private bool oldKinematic, oldGravity, oldPosition, oldRotation, wasHeld;

    public InputActionProperty leftTrigger;
    public InputActionProperty rightTrigger;

    private bool wasThrown;

    private Vector3 pendingThrowVelocity;
    private bool applyThrowVelocity;

    public Transform playerTransform;

    void OnEnable()
    {
        leftTrigger.action.Enable();
        rightTrigger.action.Enable();
    }

    void OnDisable()
    {
        leftTrigger.action.Disable();
        rightTrigger.action.Disable();
    }

    void Start()
    {
        // haal componenten op en stel de juiste begin instellingen in

        grab = GetComponent<XRGrabInteractable>();
        rb = GetComponent<Rigidbody>();

        grab.selectMode = InteractableSelectMode.Single;

        if (rb != null)
        {
            oldKinematic = rb.isKinematic;
            oldGravity = rb.useGravity;
        }
        grab.throwOnDetach = false;
        
        oldPosition = grab.trackPosition;
        oldRotation = grab.trackRotation;

        rb.isKinematic = false;
    }

    void LateUpdate()
    {
        if (grab == null) return;

        bool held = grab.isSelected;

        if (!held)
        {
            if (wasHeld && !wasThrown)
            {
                Restore();
            }

            isInRightHanded = false;
            isInLeftHanded = false;
            primaryHandHandle = null;
            wasHeld = false;
            wasThrown = false;
            return;
        }

        if (!wasHeld)
        {
            if (rb != null)
            {
                rb.isKinematic = true;
                rb.useGravity = false;
            }

            grab.trackPosition = false;
            grab.trackRotation = false;
            wasHeld = true;
        }

        UpdateHand();

        if (primaryHandHandle != null)
        {
            transform.SetPositionAndRotation(
                primaryHandHandle.position,
                primaryHandHandle.rotation
            );
        }

        // rock throw
        bool leftPressed = leftTrigger.action.WasPressedThisFrame();
        bool rightPressed = rightTrigger.action.WasPressedThisFrame();

        if ((isInLeftHanded && leftPressed) ||
            (isInRightHanded && rightPressed) ||
            Input.GetKeyDown(KeyCode.Space))
        {
            ThrowRock();
        }
    }

    void FixedUpdate()
    {
        if (!applyThrowVelocity || rb == null) return;

        rb.isKinematic = false;
        rb.useGravity = true;

        rb.linearVelocity = pendingThrowVelocity;
        rb.angularVelocity = Vector3.zero;

        applyThrowVelocity = false;
    }

    void Restore()
    {
        // restore de oude instellingen van het object na het loslaten

        if (rb != null)
        {
            rb.isKinematic = oldKinematic;
            rb.useGravity = oldGravity;
        }

        grab.trackPosition = oldPosition;
        grab.trackRotation = oldRotation;
    }

    void UpdateHand()
    {
        // check welke hand het object vasthoudt links of rechts

        isInRightHanded = false;
        isInLeftHanded = false;

        IReadOnlyList<IXRSelectInteractor> hands = grab.interactorsSelecting;

        if (hands.Count == 0)
        {
            primaryHandHandle = null;
            return;
        }

        string hand = hands[0].transform.name.ToLower();

        if (hands[0].transform.parent != null)
            hand += hands[0].transform.parent.name.ToLower();

        isInLeftHanded = hand.Contains("left");
        isInRightHanded = hand.Contains("right");

        primaryHandHandle = isInLeftHanded ? leftHandTransform : isInRightHanded ? rightHandTransform : null;
    }

    public void ResetRock()
    {
        rb.isKinematic = false;

        if (grab == null) return;

        if (grab.isSelected)
        {
            var interactor = grab.interactorsSelecting[0];
            grab.interactionManager.SelectExit(interactor, grab);
        }

        grab.enabled = true;

        oldPosition = grab.trackPosition;
        oldRotation = grab.trackRotation;

        if (rb != null)
        {
            rb.isKinematic = oldKinematic;
            rb.useGravity = oldGravity;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        grab.trackPosition = oldPosition;
        grab.trackRotation = oldRotation;
    }

    void ThrowRock()
    {
        if (!grab.isSelected || rb == null) return;
        if (primaryHandHandle == null || playerTransform == null) return;

        Vector3 throwDirection = primaryHandHandle.forward.normalized;

        Vector3 playerForward = playerTransform.forward.normalized;

        if (Vector3.Dot(throwDirection, playerForward) < 0f)
        {
            throwDirection = playerForward;
        }

        pendingThrowVelocity = throwDirection * 8f;

        wasThrown = true;
        wasHeld = false;

        var interactor = grab.interactorsSelecting[0];

        grab.interactionManager.SelectExit(interactor, grab);

        grab.trackPosition = oldPosition;
        grab.trackRotation = oldRotation;

        rb.isKinematic = false;
        rb.useGravity = true;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        applyThrowVelocity = true;
    }
}
