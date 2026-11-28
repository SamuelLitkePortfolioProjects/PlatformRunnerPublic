
[System.Serializable]
public class PlayerData
{
    public int materialIndex;

    public int hatIndex;   // NEW
    public int capeIndex;  // NEW

    public PlayerData(int index)
    {
        materialIndex = index;

        hatIndex = -1;
        capeIndex = -1;
    }
}
