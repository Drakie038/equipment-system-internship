
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class ShootBullet : MonoBehaviour
{
    private XRGrabInteractable grabInteractable;
    private Rigidbody rb;

    public Transform rightHandHandleTransform;
    public Transform leftHandHandleTransform;

    [Space]
    public bool isInRightHanded;
    public bool isInLeftHanded;

    public Transform primaryHandHandle;

    private bool wasHeld;

    // Original Rigidbody settings
    private bool originalIsKinematic;
    private bool originalUseGravity;

    // Original XR Grab settings
    private bool originalTrackPosition;
    private bool originalTrackRotation;

    void Start()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
        rb = GetComponent<Rigidbody>();

        grabInteractable.selectMode = InteractableSelectMode.Single;

        if (rb != null)
        {
            originalIsKinematic = rb.isKinematic;
            originalUseGravity = rb.useGravity;
        }

        originalTrackPosition = grabInteractable.trackPosition;
        originalTrackRotation = grabInteractable.trackRotation;
    }

    void LateUpdate()
    {
        if (grabInteractable == null) return;

        bool isBeingHeld = grabInteractable.isSelected;

        // Object is released
        if (!isBeingHeld)
        {
            if (wasHeld)
            {
                RestoreNormalState();
            }

            isInRightHanded = false;
            isInLeftHanded = false;
            primaryHandHandle = null;

            wasHeld = false;
            return;
        }

        // Object has just been picked up
        if (!wasHeld)
        {
            PrepareForHolding();
            wasHeld = true;
        }

        UpdateHandStates();

        if (primaryHandHandle != null)
        {
            ApplySnap(primaryHandHandle);
        }
    }

    private void PrepareForHolding()
    {
        // Disable physics movement
        if (rb != null)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }

        // Disable XR Grab position and rotation tracking
        grabInteractable.trackPosition = false;
        grabInteractable.trackRotation = false;
    }

    private void RestoreNormalState()
    {
        // Restore Rigidbody
        if (rb != null)
        {
            rb.isKinematic = originalIsKinematic;
            rb.useGravity = originalUseGravity;
        }

        // Restore XR Grab
        grabInteractable.trackPosition = originalTrackPosition;
        grabInteractable.trackRotation = originalTrackRotation;
    }

    private void UpdateHandStates()
    {
        isInRightHanded = false;
        isInLeftHanded = false;

        IReadOnlyList<IXRSelectInteractor> selecting =
            grabInteractable.interactorsSelecting;

        if (selecting.Count == 0)
        {
            primaryHandHandle = null;
            return;
        }

        if (IsLeftInteractor(selecting[0]))
        {
            isInLeftHanded = true;
            primaryHandHandle = leftHandHandleTransform;
        }
        else if (IsRightInteractor(selecting[0]))
        {
            isInRightHanded = true;
            primaryHandHandle = rightHandHandleTransform;
        }
        else
        {
            primaryHandHandle = null;
        }
    }

    private void ApplySnap(Transform target)
    {
        if (target == null) return;

        transform.position = target.position;
        transform.rotation = target.rotation;
    }

    private bool IsLeftInteractor(IXRSelectInteractor interactor)
    {
        string interactorName = interactor.transform.name.ToLower();

        string parentName = interactor.transform.parent != null
            ? interactor.transform.parent.name.ToLower()
            : "";

        return interactorName.Contains("left") ||
               parentName.Contains("left");
    }

    private bool IsRightInteractor(IXRSelectInteractor interactor)
    {
        string interactorName = interactor.transform.name.ToLower();

        string parentName = interactor.transform.parent != null
            ? interactor.transform.parent.name.ToLower()
            : "";

        return interactorName.Contains("right") ||
               parentName.Contains("right");
    }
}
