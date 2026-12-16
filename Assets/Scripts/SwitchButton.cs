using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class SwitchButton : MonoBehaviour
{
    private XRBaseInteractable interactable;

    public GunLogic gunLogic;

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
        interactable = GetComponent<XRBaseInteractable>();
    }

    void Update()
    {
        if (interactable != null && interactable.isHovered &&
            (
                leftTrigger.action.WasPressedThisFrame() ||
                rightTrigger.action.WasPressedThisFrame() ||
                Input.GetKeyDown(KeyCode.Space)
            ))
        {
            SwitchMode();
        }
    }

    void SwitchMode()
    {
        if (gunLogic == null) return;

        if (gunLogic.singleMode)
        {
            gunLogic.singleMode = false;
            gunLogic.automaticMode = true;
        }
        else
        {
            gunLogic.singleMode = true;
            gunLogic.automaticMode = false;
        }
    }
}
