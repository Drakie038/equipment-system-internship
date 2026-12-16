using UnityEngine;

public class HatManager : MonoBehaviour
{
    public HatLogic[] hats;

    private HatLogic currentHat;

    public void EquipHat(HatLogic newHat)
    {
        if (newHat == null) return;

        if (currentHat == newHat) return;

        if (currentHat != null)
        {
            currentHat.UnequipHat();
        }

        currentHat = newHat;
        currentHat.SetEquipped();
    }

    public void ResetAllHats()
    {
        currentHat = null;

        foreach (HatLogic hat in hats)
        {
            if (hat != null)
            {
                hat.ResetToStart();
            }
        }
    }

    public void RemoveEquippedHat(HatLogic hat)
    {
        if (currentHat == hat)
        {
            currentHat = null;
        }
    }
}