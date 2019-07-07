using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class AlienViewContainerManager : MonoBehaviour, IDataObject<Alien>
{
    [SerializeField] ParticleSystem itemParticles;

    public Alien DataObject { get; set; }

    private AlienObj m_alienObject;

    public void Setup(Alien dataObj)
    {
        DataObject = dataObj;

        m_alienObject = AlienObjectManager.Instance.CreateAlienGameObject(DataObject, true);

        m_alienObject.transform.SetParent(transform);
        m_alienObject.transform.localPosition = Vector3.zero;
    }

    public void ShowItem()
    {
        InventoryItemAsset asset = ItemObjectManager.Instance.GetAssetForItem(DataObject.FavouriteItem);
        InventoryItemObj itemObj = ItemObjectManager.Instance.CreateItemGameObject(asset.GetItem(), false);

        itemObj.transform.SetParent(transform);
        itemObj.transform.localPosition = Vector3.up * 5;
        itemObj.transform.localScale = Vector3.one * 0.5f;

        itemObj.transform.DOLocalMoveY(10, 2).From().SetRelative();

        m_alienObject.DoWaveAnim();

        itemParticles.gameObject.SetActive(true);
    }
}
