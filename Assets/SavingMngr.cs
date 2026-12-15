
using UnityEngine;

public class SavingMngr : MonoBehaviour
{
    private PlayerManager playerManager;

    private const string ShardKey = "Glass Shards";

    void Awake()
    {
        playerManager = FindAnyObjectByType<PlayerManager>();

        if (playerManager == null)
            return;

        LoadGame();
    }

    public void SaveGame()
    {
        if (playerManager == null)
            return;

        PlayerPrefs.SetFloat(ShardKey, playerManager.GlassShards);
        PlayerPrefs.Save();
    }

    public void LoadGame()
    {
        if (playerManager == null)
            return;

        playerManager.GlassShards = PlayerPrefs.GetFloat(ShardKey, 0f);
    }

    [ContextMenu("Reset Save")]
    public void ResetSave()
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
    }
}
