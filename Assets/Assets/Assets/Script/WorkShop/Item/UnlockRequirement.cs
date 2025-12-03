using UnityEngine;

[System.Serializable]
public class UnlockRequirement 
{
    public int RequiredLevel = 1;

    public bool CanUnlock(Player player)
    {
        return player.Level >= RequiredLevel;
    }
}
