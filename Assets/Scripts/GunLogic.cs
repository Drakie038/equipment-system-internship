using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.InputSystem;

public class GunLogic : MonoBehaviour
{
    private XRGrabInteractable grab;
    private Rigidbody rb;

    public GunMagazineLogic gunMagazine;

    [Space]

    public Transform rightHandTransform;
    public Transform leftHandTransform;
    public Transform bulletSpawnPoint;

    [Space]

    public float fireRate;
    private float shootCooldown;
    public GameObject Bullet;

    [Space]

    public InputActionProperty leftTrigger;
    public InputActionProperty rightTrigger;

    private Transform primaryHandHandle;

    [Space]

    public bool isInRightHanded, isInLeftHanded;

    [Space]

    public bool canShoot;
    public bool singleMode;
    public bool automaticMode;

    public GameObject switchButton;

    private bool oldKinematic, oldGravity, oldPosition, oldRotation, wasHeld;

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

        singleMode = true;
    }


    void Update()
    {
        canShoot = (isInLeftHanded || isInRightHanded) &&
                   gunMagazine.IsReloaded &&
                   gunMagazine.bulletCount > 0;

        if (!canShoot) return;

        bool triggerPressed =
            (isInLeftHanded && leftTrigger.action.WasPressedThisFrame()) ||
            (isInRightHanded && rightTrigger.action.WasPressedThisFrame()) ||
            Input.GetKeyDown(KeyCode.Space);

        bool triggerHeld =
            (isInLeftHanded && leftTrigger.action.IsPressed()) ||
            (isInRightHanded && rightTrigger.action.IsPressed());

        if (singleMode && triggerPressed && shootCooldown <= 0f)
        {
            Shoot();
            shootCooldown = fireRate;
        }
        else if (automaticMode && triggerHeld && shootCooldown <= 0f)
        {
            Shoot();
            shootCooldown = fireRate;
        }

        if (shootCooldown > 0f)
        {
            shootCooldown -= Time.deltaTime;
        }
    }


    void LateUpdate()
    {
        // check of het object word vastgehouden en update de handpositie en rotatie indien nodig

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
                primaryHandHandle.rotation
            );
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

    public void Shoot()
    {
        GameObject newBullet = Instantiate(Bullet, bulletSpawnPoint.position, bulletSpawnPoint.rotation);
        gunMagazine.bulletCount -= 1;
    }

    public void ResetGun()
    {
        canShoot = false;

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
