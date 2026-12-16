
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class SwitchButton : MonoBehaviour
{
    private XRBaseInteractable interactable;
    private Renderer rend;

    public GunLogic gunLogic;

    [Space]

    public Color singleColor = Color.red;
    public Color automaticColor = Color.green;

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
        rend = GetComponent<Renderer>();

        UpdateColor();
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

        UpdateColor();
    }

    void UpdateColor()
    {
        if (rend == null || gunLogic == null) return;

        rend.material.color = gunLogic.singleMode
            ? singleColor
            : automaticColor;
    }
}
