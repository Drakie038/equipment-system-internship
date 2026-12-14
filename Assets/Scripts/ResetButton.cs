
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;

public class ResetButton : MonoBehaviour
{
    public GameObject Gun;
    public GameObject GunMagazine;

    private Vector3 gunStartPosition;
    private Quaternion gunStartRotation;
    private Vector3 gunStartScale;

    private Vector3 magazineStartPosition;
    private Quaternion magazineStartRotation;
    private Vector3 magazineStartScale;

    public GunMagazineLogic gunMagazineLogic;
    public GunLogic gunLogic;

    void Start()
    {
        // Gun start transform opslaan
        gunStartPosition = Gun.transform.position;
        gunStartRotation = Gun.transform.rotation;

        // GunMagazine start transform opslaan
        magazineStartPosition = GunMagazine.transform.position;
        magazineStartRotation = GunMagazine.transform.rotation;
    }

    public void ResetObjects()
    {
        // Gun terugzetten
        Gun.transform.position = gunStartPosition;
        Gun.transform.rotation = gunStartRotation;

        // GunMagazine terugzetten
        GunMagazine.transform.position = magazineStartPosition;
        GunMagazine.transform.rotation = magazineStartRotation;

        gunMagazineLogic.ResetGunMagazine();
        gunLogic.ResetGun();
    }
}
