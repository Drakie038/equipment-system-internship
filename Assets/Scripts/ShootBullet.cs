
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class ShootBullet : MonoBehaviour
{
    private XRGrabInteractable grabInteractable;

    public Transform rightHandHandleTransform;
    public Transform leftHandHandleTransform;

    [Space]
    public bool isInRightHanded;
    public bool isInLeftHanded;

    private Transform primaryHandHandle;

    private Transform firstHandInteractorTransform;
    private Transform secondHandInteractorTransform;

    void Start()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
    }

    public void LateUpdate()
    {
        if (grabInteractable == null) return;

        bool isBeingHeld = grabInteractable.isSelected;

        if (!isBeingHeld)
        {
            isInRightHanded = false;
            isInLeftHanded = false;

            primaryHandHandle = null;
            firstHandInteractorTransform = null;
            secondHandInteractorTransform = null;

            return;
        }

        UpdateHandStates();

        if (primaryHandHandle != null)
        {
            ApplySnap(primaryHandHandle);
        }
    }

    private void UpdateHandStates()
    {
        isInRightHanded = false;
        isInLeftHanded = false;

        firstHandInteractorTransform = null;
        secondHandInteractorTransform = null;

        IReadOnlyList<IXRSelectInteractor> selecting =
            grabInteractable.interactorsSelecting;

        foreach (IXRSelectInteractor interactor in selecting)
        {
            if (IsLeftInteractor(interactor))
                isInLeftHanded = true;
            else if (IsRightInteractor(interactor))
                isInRightHanded = true;
        }

        if (selecting.Count >= 1)
            firstHandInteractorTransform = selecting[0].transform;

        if (selecting.Count >= 2)
            secondHandInteractorTransform = selecting[1].transform;

        if (selecting.Count > 0)
        {
            if (IsLeftInteractor(selecting[0]))
                primaryHandHandle = leftHandHandleTransform;
            else if (IsRightInteractor(selecting[0]))
                primaryHandHandle = rightHandHandleTransform;
        }
    }

    public void ApplySnap(Transform targetParent)
    {
        if (targetParent == null) return;

        transform.SetParent(targetParent);

        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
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
