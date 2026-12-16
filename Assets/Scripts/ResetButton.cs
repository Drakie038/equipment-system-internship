
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class ResetButton : MonoBehaviour
{
    private XRBaseInteractable interactable;

    public GameObject Gun;
    public GameObject GunMagazine;
    public GameObject Flashlight;
    public GameObject[] Hat;
    public GameObject Dummy;

    private Vector3 gunStartPosition;
    private Quaternion gunStartRotation;

    private Vector3 magazineStartPosition;
    private Quaternion magazineStartRotation;

    private Vector3 flashlightStartPosition;
    private Quaternion flashlightStartRotation;

    private Vector3[] hatStartPositions;
    private Quaternion[] hatStartRotations;

    private Vector3 dummyStartPosition;
    private Quaternion dummyStartRotation;

    public GunMagazineLogic gunMagazineLogic;
    public GunLogic gunLogic;
    public FlashlightLogic flashlightLogic;
    public HatManager hatManager;

    public InputActionProperty leftTrigger;
    public InputActionProperty rightTrigger;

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
        gunStartPosition = Gun.transform.position;
        gunStartRotation = Gun.transform.rotation;

        magazineStartPosition = GunMagazine.transform.position;
        magazineStartRotation = GunMagazine.transform.rotation;

        flashlightStartPosition = Flashlight.transform.position;
        flashlightStartRotation = Flashlight.transform.rotation;

        hatStartPositions = new Vector3[Hat.Length];
        hatStartRotations = new Quaternion[Hat.Length];

        dummyStartPosition = Dummy.transform.position;
        dummyStartRotation = Dummy.transform.rotation;

        interactable = GetComponent<XRBaseInteractable>();

        for (int i = 0; i < Hat.Length; i++)
        {
            hatStartPositions[i] = Hat[i].transform.position;
            hatStartRotations[i] = Hat[i].transform.rotation;
        }
    }

    private void Update()
    {
        if (interactable != null && interactable.isHovered &&
            (
                leftTrigger.action.WasPressedThisFrame() ||
                rightTrigger.action.WasPressedThisFrame() ||
                Input.GetKeyDown(KeyCode.Space)
            ))
        {
            ResetObjects();
        }
    }

    public void ResetObjects()
    {
        Gun.transform.position = gunStartPosition;
        Gun.transform.rotation = gunStartRotation;

        GunMagazine.transform.position = magazineStartPosition;
        GunMagazine.transform.rotation = magazineStartRotation;

        Flashlight.transform.position = flashlightStartPosition;
        Flashlight.transform.rotation = flashlightStartRotation;

        for (int i = 0; i < Hat.Length; i++)
        {
            Hat[i].transform.position = hatStartPositions[i];
            Hat[i].transform.rotation = hatStartRotations[i];
        }

        Dummy.transform.position = dummyStartPosition;
        Dummy.transform.rotation = dummyStartRotation;

        gunMagazineLogic.ResetGunMagazine();
        gunLogic.ResetGun();
        flashlightLogic.ResetFlashlight();
        hatManager.ResetAllHats();
    }
}
