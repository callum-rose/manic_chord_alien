using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Utils;

public class AlienViewCanvasManager : MonoBehaviour, IDataObject<Alien>
{
    [SerializeField] NavBarManager navBarManager;
    [Space]
    [SerializeField] TextMeshProUGUI nameText;
    [SerializeField] TextMeshProUGUI planetText;
    [SerializeField] TextMeshProUGUI itemText;
    [Space]
    [SerializeField] TextButton giveItemButton;
    [Space]
    [SerializeField] AlienViewContainerManager alienViewContainer;

    public Alien DataObject { get; set; }

    public void Setup(Alien dataObj)
    {
        DataObject = dataObj;

        navBarManager.SetTitle("");

        InventoryItemAsset asset = ItemObjectManager.Instance.GetAssetForItem(DataObject.FavouriteItem);

        nameText.text = DataObject.Name;
        planetText.text = "Planet - " + PlanetHelper.GetNameForPlanet(DataObject.Planet);
        itemText.text = "Likes - " + asset.name;

        if (AlienItemManager.Instance.HasAlienBeenGivenItem(DataObject))
            itemText.fontStyle = FontStyles.Strikethrough;

        giveItemButton.gameObject.SetActive(false);

        if (!AlienItemManager.Instance.HasAlienBeenGivenItem(DataObject))
        {
            if (InventoryManager.Instance.OwnsItemNonExact(DataObject.FavouriteItem))
            {
                giveItemButton.gameObject.SetActive(true);
                giveItemButton.Text = string.Format("Give {0} a{1} {2} from your inventory?",
                    DataObject.Name,
                    new List<char> { 'a', 'e', 'i', 'o', 'u' }.Contains(DataObject.FavouriteItem.ToString()[0]) ? "n" : "",
                    asset.name
                );

                giveItemButton.OnClick += () => GiveItem(asset.GetItem());
            }
        }
        else
        {
            alienViewContainer.ShowItem();
            itemText.gameObject.SetActive(false);
        }
    }

    private void GiveItem(Item item)
    {
        if (!InventoryManager.Instance.RemoveItem(item))
            LogUtil.WriteError("No idea here");

        AlienItemManager.Instance.AlienGivenItem(DataObject);

        itemText.fontStyle = FontStyles.Strikethrough;

        giveItemButton.gameObject.SetActive(false);
        itemText.gameObject.SetActive(false);

        alienViewContainer.ShowItem();
    }
}
