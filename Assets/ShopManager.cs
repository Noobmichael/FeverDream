
using JetBrains.Annotations;
using UnityEngine;

public class ShopManager : MonoBehaviour
{
    public enum ItemType
    {
        Jetpack,
        Plant,
        Tesseract,
        ColorCode,
        Mjolnir,
        PiggyBank,
        Atom,
        Glassses,
        Feverdream,
        ColorCodeTwo,
        ColorCodeThree
    }

    public GameObject player;
    public ItemType itemToSell;
    public GameObject sellUI;

    public bool canbuy = true;
    public float price = 5f;
    public EndingManager endingManager;

    private PlayerManager playerManager;

    void Start()
    {
        playerManager = player.GetComponent<PlayerManager>();
        sellUI.SetActive(false);

        if (!playerManager.upgradesLoaded)
        {
            LoadUpgrades();
            playerManager.upgradesLoaded = true;
        }

        if (PlayerPrefs.GetInt("Upgrade_" + itemToSell, 0) == 1)
            canbuy = false;
    }

    void Update()
    {
        float distance = Vector3.Distance(
            player.transform.position,
            transform.position
        );

        bool inRange = distance < 5 && canbuy;
        sellUI.SetActive(inRange);

        if (inRange && Input.GetKeyDown(KeyCode.J))
            BuyItem();
    }

    public void BuyItem()
    {
        if (!canbuy)
            return;

        if (PlayerPrefs.GetInt("Upgrade_" + itemToSell, 0) == 1)
            return;

        if (!playerManager.SpendShards(price))
            return;

        ApplyUpgrade(itemToSell);
        SaveUpgrade(itemToSell);

        canbuy = false;
        sellUI.SetActive(false);
    }

    public void ApplyUpgrade(ItemType item)
    {
        switch (item)
        {
            case ItemType.Jetpack:
                playerManager.Verticalspeed += 5;
                playerManager.speed += 4;
                break;

            case ItemType.Plant:
                playerManager.ShardMultiplier += 1f;
                break;

            case ItemType.Tesseract:
                playerManager.invertControls = true;
                playerManager.speed *= 3;
                playerManager.Verticalspeed *= 2;
                break;

            case ItemType.ColorCode:
            HueShift hueShift = FindFirstObjectByType<HueShift>();
                if (hueShift != null)
                    hueShift.Activate();

                playerManager.ShardMultiplier += 15f;
                break;

            case ItemType.Mjolnir:
                playerManager.EnablePassiveIncome();
                playerManager.amountOfIncome += 5;
                break;

            case ItemType.PiggyBank:
                playerManager.amountOfIncome += 50;
                playerManager.passiveIncomeCldwn += 5;
                break;

            case ItemType.Atom:
                playerManager.MakePlayerSmol();
                break;

            case ItemType.Glassses:
                Camera playerCamera = playerManager.Camera.GetComponent<Camera>();

                if (playerCamera != null)
                    playerCamera.orthographicSize *= 2;

                break;
            case ItemType.Feverdream:
                endingManager.ToggleEnd();
                break;
            case ItemType.ColorCodeTwo:
                playerManager.ShardMultiplier += 25f;
                break;
            case ItemType.ColorCodeThree:
                playerManager.ShardMultiplier += 50f;
                break;
        }
    }

    public void SaveUpgrade(ItemType item)
    {
        PlayerPrefs.SetInt("Upgrade_" + item, 1);
        PlayerPrefs.Save();
    }

    public void LoadUpgrades()
    {
        foreach (ItemType item in System.Enum.GetValues(typeof(ItemType)))
        {
            if (PlayerPrefs.GetInt("Upgrade_" + item, 0) == 1)
                ApplyUpgrade(item);
        }
    }
}
