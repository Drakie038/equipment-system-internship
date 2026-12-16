using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.InputSystem;

public class FlashlightLogic : MonoBehaviour
{
    private XRGrabInteractable grab;

    private Rigidbody rb;

    public Transform rightHandTransform;
    public Transform leftHandTransform;

    private Transform primaryHandHandle;

    public bool isInRightHanded, isInLeftHanded;

    private bool oldKinematic, oldGravity, oldPosition, oldRotation, wasHeld;

    public Light light;

    public InputActionProperty leftTrigger;
    public InputActionProperty rightTrigger;

    public float flashlightCooldown;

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

        oldPosition = grab.trackPosition;
        oldRotation = grab.trackRotation;

        rb.isKinematic = false;

        light.enabled = false;
    }

    void LateUpdate()
    {
        if (grab == null) return;

        bool held = grab.isSelected;

        if (!held)
        {
            if (wasHeld) Restore();

            isInRightHanded = false;
            isInLeftHanded = false;
            primaryHandHandle = null;
            wasHeld = false;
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
                primaryHandHandle.rotation * Quaternion.Euler(0, 180, 0)
            );
        }

        // flashlight logica

        if (((isInLeftHanded && leftTrigger.action.WasPressedThisFrame()) || (isInRightHanded && rightTrigger.action.WasPressedThisFrame()) || Input.GetKey(KeyCode.Space)) && flashlightCooldown < 0.1)
        {
            light.enabled = !light.enabled;

            flashlightCooldown = 0.25f;
        }

        if  (flashlightCooldown > 0.1)
        {
            flashlightCooldown -= Time.deltaTime;
        }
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

    public void ResetFlashlight()
    {
        light.enabled = false;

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
}
