using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class AlienViewCanvasManager : MonoBehaviour, IDataObject<Alien>
{
    [SerializeField] NavBarManager navBarManager;
    [Space]
    [SerializeField] TextMeshProUGUI nameText;
    [SerializeField] TextMeshProUGUI planetText;
    [SerializeField] TextMeshProUGUI itemText;
    [Space]
    [SerializeField] TextButton giveItemButton;

    public Alien DataObject { get; set; }

    public void Setup(Alien dataObj)
    {
        DataObject = dataObj;

        navBarManager.SetTitle("");

        nameText.text = DataObject.Name;
        planetText.text = "Planet - " + DataObject.Planet.ToString().ToUpper();
        itemText.text = "Favourite Thing - " + DataObject.FavouriteItem.ToString().ToUpper();

        if (InventoryManager.Instance.OwnsItemNonExact(DataObject.FavouriteItem))
        {
            giveItemButton.gameObject.SetActive(true);
            giveItemButton.Text = string.Format("Give {0} a{1} {2}",
                DataObject.Name,
                new List<char> { 'a', 'e', 'i', 'o', 'u' }.Contains(DataObject.FavouriteItem.ToString()[0]) ? "n" : "",
                DataObject.FavouriteItem
            );
        }
        else
        {
            giveItemButton.gameObject.SetActive(false);
        }
    }
}
