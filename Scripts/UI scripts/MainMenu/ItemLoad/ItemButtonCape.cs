using UnityEngine;

public class ItemButtonCape : MonoBehaviour
{
    public int PositionInList;
    public HatEquip Equip;
    public void CapeButton()
    {
        Equip.ActivateCapeObject(PositionInList);
    }
}
