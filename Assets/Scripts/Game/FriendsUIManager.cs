using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using CustomExtensions;
using TMPro;
using Utils;

public class FriendsUIManager : MonoBehaviour
{
    [SerializeField] LevelPanel levelPanel;
    [Space]
    [SerializeField] AlienCard alienCardPrefab;
    [SerializeField] RectTransform alienCardContainer;
    [SerializeField] TextMeshProUGUI noFriendsText;

    private List<AlienCard> m_cards = new List<AlienCard>();

    private void Awake()
    {
        AlienItemManager.OnAlienGotItem += OnAlienGotItem;
    }

    public void Init()
    {
        levelPanel.Init();

        SetupMetAliens();
    }

    private void OnDestroy()
    {
        AlienItemManager.OnAlienGotItem -= OnAlienGotItem;
    }

    private void SetupMetAliens()
    {
        alienCardContainer.DestroyAllChildren();

        List<Alien> aliens = AlienMeetManager.Instance.GetAllAliensMet();

        if (aliens.Count == 0)
        {
            noFriendsText.gameObject.SetActive(true);
            alienCardContainer.gameObject.SetActive(false);
            return;
        }

        foreach (Alien a in aliens)
        {
            AlienCard newCard = Instantiate(alienCardPrefab, alienCardContainer);
            newCard.Setup(a);

            bool hasItemAlready = AlienItemManager.Instance.HasAlienBeenGivenItem(a);
            newCard.SetFavouriteItemState(hasItemAlready);
        }
    }

    private void OnAlienGotItem(Alien alien)
    {
        AlienCard card = m_cards.Find(ac => ac.DataObject == alien);

        if (card == null)
        {
            LogUtil.WriteError("Can't find card");
            return;
        }

        card.SetFavouriteItemState(true);
    }
}
