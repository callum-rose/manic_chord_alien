using UnityEngine;
using System.Collections;
using CustomExtensions;

[RequireComponent(typeof(Collider))]
public class InventoryItemObj : MonoBehaviour, IDataObject<Item>
{
    public Item DataObject { get; set; }

    public delegate void PlayerInteractEvent(InventoryItemObj itemObj);
    public static PlayerInteractEvent OnPlayerInteract;

    public Vector2 Position => transform.position.XZ2XY();

    private bool m_playerNear;

    public void Setup(Item dataObj)
    {
        DataObject = dataObj;
    }

    private void OnEnable()
    {
        PlayerLocation.OnPlayerTargetPosChangeEvent += OnPlayerLocationUpdate;
    }

    private void OnDisable()
    {
        PlayerLocation.OnPlayerTargetPosChangeEvent -= OnPlayerLocationUpdate;
    }

    private void OnDestroy()
    {
        PlayerLocation.OnPlayerTargetPosChangeEvent -= OnPlayerLocationUpdate;
    }

    private void OnPlayerLocationUpdate(Vector2 position)
    {
        const float dist = 8;
        m_playerNear = Vector2.SqrMagnitude(position - Position) < dist * dist;
    }

    private void OnMouseUpAsButton()
    {
        if (ViewManager.Instance.CurrentView == View.GAME)
            if (m_playerNear)
                OnPlayerInteract?.Invoke(this);
    }
}
