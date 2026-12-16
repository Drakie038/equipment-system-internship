using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.InputSystem;
using TMPro;

public class GunMagazineLogic : MonoBehaviour
{
    private XRGrabInteractable grab;
    private Rigidbody rb;
    private BoxCollider bc;
    public GunLogic gunLogic;

    public GameObject Gun;
    public Transform GunMagazineEnter;
    public Transform GunMagazineInside;

    [Space]

    public float AnimationSpeed;
    public float RotationSpeed;

    [Space]

    public bool IsReloaded;

    [Space]

    public int bulletCount;

    public GameObject bulletCanvas;
    public TMP_Text bulletCountText;

    public int maxBulletCount = 10;

    public Color fullAmmoColor = Color.green;
    public Color mediumAmmoColor = new Color(1f, 0.5f, 0f);
    public Color lowAmmoColor = Color.red;

    [Space]

    public Transform rightHandTransform;
    public Transform leftHandTransform;

    private Transform primaryHandHandle;

    [Space]

    public bool isInRightHanded, isInLeftHanded;

    private bool oldKinematic, oldGravity, oldPosition, oldRotation, wasHeld;

    private bool hasDropped;

    public InputActionProperty leftTrigger;
    public InputActionProperty rightTrigger;

    private Vector3 canvasStartPosition;
    private bool canvasStartPositionSaved = false;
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
        bc = GetComponent<BoxCollider>();

        grab.selectMode = InteractableSelectMode.Single;

        if (rb != null)
        {
            oldKinematic = rb.isKinematic;
            oldGravity = rb.useGravity;
        }

        oldPosition = grab.trackPosition;
        oldRotation = grab.trackRotation;

        bc.enabled = true;
        rb.isKinematic = false;

        if (bulletCanvas != null)
        {
            canvasStartPosition = bulletCanvas.transform.localPosition;
            canvasStartPositionSaved = true;
        }
    }

    private bool isReloading = false;

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == Gun && !IsReloaded && bulletCount > 0 && !isReloading)
        {
            StartCoroutine(AutoReload());
        }
    }

    IEnumerator AutoReload()
    {
        isReloading = true;

        // Automatisch loslaten uit de hand
        if (grab.isSelected)
        {
            grab.interactionManager.SelectExit(
                grab.interactorsSelecting[0],
                grab
            );
        }

        // Herstel de Rigidbody-instellingen
        if (rb != null)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }

        // Stop handbesturing
        wasHeld = false;
        isInRightHanded = false;
        isInLeftHanded = false;
        primaryHandHandle = null;

        // Start de reloadanimatie
        yield return StartCoroutine(ReloadAnimation());

        isReloading = false;
    }

    void LateUpdate()
    {
        UpdateBulletUI();

        if (IsReloaded && bulletCount <= 0 && !hasDropped)
        {
            DropMagazine();
            return;
        }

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

        // gebruik magazine
        if (((isInLeftHanded && leftTrigger.action.WasPressedThisFrame()) ||
            (isInRightHanded && rightTrigger.action.WasPressedThisFrame()) ||
            Input.GetKey(KeyCode.Space)) &&
            !IsReloaded &&
            (gunLogic.isInLeftHanded || gunLogic.isInRightHanded))
            StartCoroutine(ReloadAnimation());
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
        rb.isKinematic = false;
        rb.useGravity = true;
        bc.enabled = true;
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

    IEnumerator ReloadAnimation()
    {
        rb.useGravity = false;

        grab.trackPosition = false;
        grab.trackRotation = false;

        bc.enabled = false;

        rb.isKinematic = true;

        transform.SetParent(Gun.transform, true);

        while (Vector3.Distance(transform.position, GunMagazineEnter.position) > 0.01f ||
               Quaternion.Angle(transform.rotation, GunMagazineEnter.rotation) > 0.5f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                GunMagazineEnter.position,
                AnimationSpeed * Time.deltaTime
            );

            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                GunMagazineEnter.rotation,
                RotationSpeed * Time.deltaTime
            );

            yield return null;
        }

        transform.SetPositionAndRotation(
            GunMagazineEnter.position,
            GunMagazineEnter.rotation
        );


        while (Vector3.Distance(transform.position, GunMagazineInside.position) > 0.001f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                GunMagazineInside.position,
                AnimationSpeed * Time.deltaTime
            );

            if (bulletCanvas != null)
            {
                Vector3 targetCanvasPosition = canvasStartPosition + new Vector3(0f, -0.15f, 0f);

                bulletCanvas.transform.localPosition = Vector3.MoveTowards(
                    bulletCanvas.transform.localPosition,
                    targetCanvasPosition,
                    (AnimationSpeed * 3) * Time.deltaTime
                );
            }

            yield return null;
        }

        IsReloaded = true;
        hasDropped = false;
    }

    public void DropMagazine()
    {
        hasDropped = true;
        IsReloaded = false;

        transform.SetParent(null, true);

        if (bulletCanvas != null && canvasStartPositionSaved)
        {
            bulletCanvas.transform.localPosition = canvasStartPosition;
        }

        if (grab.isSelected)
        {
            grab.interactionManager.SelectExit(
                grab.interactorsSelecting[0],
                grab
            );
        }

        Restore();

        bc.enabled = true;

        rb.isKinematic = false;
        rb.useGravity = true;
    }

    public void ResetGunMagazine()
    {
        transform.SetParent(null, true);

        IsReloaded = false;
        hasDropped = true;

        transform.SetParent(null, true);

        bulletCount = 10;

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

        Restore();
    }

    void UpdateBulletUI()
    {
        if (bulletCanvas == null || bulletCountText == null)
            return;

        bulletCountText.text = bulletCount + "/" + maxBulletCount;

        if (bulletCount >= 8)
        {
            bulletCountText.color = fullAmmoColor;
        }
        else if (bulletCount > 3 && bulletCount < 8)
        {
            bulletCountText.color = mediumAmmoColor;
        }
        else
        {
            bulletCountText.color = lowAmmoColor;
        }
    }
}