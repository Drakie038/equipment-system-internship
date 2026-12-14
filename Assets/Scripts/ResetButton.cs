
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;

public class ResetButton : MonoBehaviour
{
    public GameObject Gun;
    public GameObject GunMagazine;
    public GameObject Flashlight;

    private Vector3 gunStartPosition;
    private Quaternion gunStartRotation;

    private Vector3 magazineStartPosition;
    private Quaternion magazineStartRotation;

    private Vector3 flashlightStartPosition;
    private Quaternion flashlightStartRotation;

    public GunMagazineLogic gunMagazineLogic;
    public GunLogic gunLogic;
    public FlashlightLogic flashlightLogic;

    void Start()
    {
        // Gun start transform opslaan
        gunStartPosition = Gun.transform.position;
        gunStartRotation = Gun.transform.rotation;

        // GunMagazine start transform opslaan
        magazineStartPosition = GunMagazine.transform.position;
        magazineStartRotation = GunMagazine.transform.rotation;

        flashlightStartPosition = Flashlight.transform.position;
        flashlightStartRotation = Flashlight.transform.rotation;
    }

    public void ResetObjects()
    {
        // Gun terugzetten
        Gun.transform.position = gunStartPosition;
        Gun.transform.rotation = gunStartRotation;

        // GunMagazine terugzetten
        GunMagazine.transform.position = magazineStartPosition;
        GunMagazine.transform.rotation = magazineStartRotation;

        Flashlight.transform.position = flashlightStartPosition;
        Flashlight.transform.rotation = flashlightStartRotation;

        gunMagazineLogic.ResetGunMagazine();
        gunLogic.ResetGun();
        flashlightLogic.ResetFlashlight();
    }
}
