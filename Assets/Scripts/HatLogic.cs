using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class HatLogic : MonoBehaviour
{
    private XRGrabInteractable grab;
    private Rigidbody rb;

    public HatManager hatManager;

    public Transform rightHandTransform;
    public Transform leftHandTransform;
    public Transform headTransform;

    private Transform primaryHandHandle;

    public bool isInRightHanded, isInLeftHanded;

    private bool oldKinematic, oldGravity;
    private bool oldPosition, oldRotation;
    private bool wasHeld;
    private bool isEquipped;

    private Vector3 startPosition;
    private Quaternion startRotation;
    private Transform startParent;

    public Vector3 headLocalPosition;
    public Vector3 headLocalRotation;

    public InputActionProperty leftTrigger;
    public InputActionProperty rightTrigger;

    [Space]

    public bool isFarmerHatLight;
    public bool isFarmerHatDirty;
    public bool isFarmerHatBrown;

    [Space]

    public bool equipFarmerHatLight;
    public bool equipFarmerHatDirty;
    public bool equipFamerHatBrown;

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
        grab = GetComponent<XRGrabInteractable>();
        rb = GetComponent<Rigidbody>();

        if (grab == null)
        {
            Debug.LogError("Hat heeft geen XRGrabInteractable!", this);
            return;
        }

        grab.selectMode = InteractableSelectMode.Single;

        startPosition = transform.position;
        startRotation = transform.rotation;
        startParent = transform.parent;

        if (rb != null)
        {
            oldKinematic = rb.isKinematic;
            oldGravity = rb.useGravity;
        }

        oldPosition = grab.trackPosition;
        oldRotation = grab.trackRotation;
    }


    void LateUpdate()
    {
        if (grab == null) return;

        if (isEquipped && grab.isSelected)
        {
            if (hatManager != null)
            {
                hatManager.RemoveEquippedHat(this);
            }

            isEquipped = false;

            transform.SetParent(null, true);

            if (rb != null)
            {
                rb.isKinematic = true;
                rb.useGravity = false;
            }

            ClearEquipState();

            wasHeld = false;
        }

        bool held = grab.isSelected;

        if (!held)
        {
            if (wasHeld)
            {
                Restore();

                if (!isEquipped && transform.parent == headTransform)
                {
                    transform.SetParent(null, true);
                }
            }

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
                primaryHandHandle.position + new Vector3(0.1f, 0f, 0f),
                primaryHandHandle.rotation
            );
        }

        bool equipPressed =
            (isInLeftHanded && leftTrigger.action.WasPressedThisFrame()) ||
            (isInRightHanded && rightTrigger.action.WasPressedThisFrame()) ||
            Input.GetKeyDown(KeyCode.Space);

        if (equipPressed && hatManager != null && !isEquipped)
        {
            hatManager.EquipHat(this);
        }
    }


    public void SetEquipped()
    {
        isEquipped = true;

        if (grab.isSelected)
        {
            var interactor = grab.interactorsSelecting[0];

            grab.interactionManager.SelectExit(interactor, grab);
        }

        wasHeld = false;

        if (rb != null)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }

        transform.SetParent(headTransform, false);

        transform.localPosition = headLocalPosition;
        transform.localRotation = Quaternion.Euler(headLocalRotation);

        equipFarmerHatLight = isFarmerHatLight;
        equipFarmerHatDirty = isFarmerHatDirty;
        equipFamerHatBrown = isFarmerHatBrown;
    }


    public void UnequipHat()
    {
        isEquipped = false;
        wasHeld = false;

        transform.SetParent(startParent, false);

        transform.position = startPosition;
        transform.rotation = startRotation;

        if (rb != null)
        {
            rb.isKinematic = oldKinematic;
            rb.useGravity = oldGravity;

            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        grab.trackPosition = oldPosition;
        grab.trackRotation = oldRotation;
        grab.enabled = true;

        isInRightHanded = false;
        isInLeftHanded = false;
        primaryHandHandle = null;

        ClearEquipState();
    }

    void Restore()
    {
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
        {
            hand += hands[0].transform.parent.name.ToLower();
        }

        isInLeftHanded = hand.Contains("left");
        isInRightHanded = hand.Contains("right");

        primaryHandHandle = isInLeftHanded
            ? leftHandTransform
            : isInRightHanded
                ? rightHandTransform
                : null;
    }

    void ClearEquipState()
    {
        equipFarmerHatLight = false;
        equipFarmerHatDirty = false;
        equipFamerHatBrown = false;
    }

    public void ResetToStart()
    {
        isEquipped = false;
        wasHeld = false;

        if (grab == null) return;


        if (grab.isSelected)
        {
            var interactor = grab.interactorsSelecting[0];
            grab.interactionManager.SelectExit(interactor, grab);
        }

        transform.SetParent(startParent, false);
        transform.position = startPosition;
        transform.rotation = startRotation;

        if (rb != null)
        {
            rb.isKinematic = oldKinematic;
            rb.useGravity = oldGravity;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        grab.trackPosition = oldPosition;
        grab.trackRotation = oldRotation;

        isInRightHanded = false;
        isInLeftHanded = false;
        primaryHandHandle = null;

        ClearEquipState();
    }

    public void ResetHats()
    {
        if (hatManager != null)
        {
            hatManager.ResetAllHats();
        }
        else
        {
            ResetToStart();
        }
    }
}