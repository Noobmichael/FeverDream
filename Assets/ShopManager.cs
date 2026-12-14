
using UnityEngine;

public class ShopManager : MonoBehaviour
{
    public enum ItemType
    {
        Jetpack,
        Plant,
        Tesseract,
        ColorCode
    }

    public GameObject player;
    public ItemType itemToSell;
    public GameObject sellUI;

    public bool canbuy = true;
    public float price = 5f;

    private PlayerManager playerManager;

    void Start()
    {
        playerManager = player.GetComponent<PlayerManager>();
        sellUI.SetActive(false);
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
        {
            BuyItem();
        }
    }

    public void BuyItem()
    {
        if (playerManager.GlassShards < price)
            return;

        playerManager.GlassShards -= price;

        switch (itemToSell)
        {
            case ItemType.Jetpack:
                playerManager.Verticalspeed += 5;
                playerManager.speed += 4;
                break;

            case ItemType.Plant:
                playerManager.ShardMultiplier += 0.5f;
                break;

            case ItemType.Tesseract:
                playerManager.invertControls = true;
                playerManager.speed *= 3;
                playerManager.Verticalspeed *= 2;
                break;
            
            case ItemType.ColorCode:
                FindFirstObjectByType<HueShift>().Activate();
                playerManager.ShardMultiplier += 3f;
                break;
        }

        canbuy = false;
        sellUI.SetActive(false);
    }
}
