using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using CustomExtensions;

public class FriendsUIManager : MonoBehaviour
{
    [SerializeField] RectTransform levelMap; //TODO

    [Space]

    [SerializeField] AlienCard alienCardPrefab;
    [SerializeField] RectTransform alienCardContainer;

    public void Init()
    {
        alienCardContainer.DestroyAllChildren();

        List<Alien> aliens = AlienMeetManager.Instance.GetAllAliensMet();

        foreach (Alien a in aliens)
        {
            AlienCard newCard = Instantiate(alienCardPrefab, alienCardContainer);
            newCard.Setup(a);
        }
    }
}
