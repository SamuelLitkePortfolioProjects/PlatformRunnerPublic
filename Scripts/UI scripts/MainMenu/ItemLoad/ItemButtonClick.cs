
using UnityEngine;


public class ItemButtonClick : MonoBehaviour
{
    public int PositionInList;
    public HatEquip Equip;
    public void OnClick()
    {
        Equip.ActivateObject(PositionInList);
    }
}
