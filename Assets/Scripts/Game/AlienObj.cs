using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using CustomExtensions;
using Utils;
using DG.Tweening;
using System.Linq;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(Collider))]
public class AlienObj : MonoBehaviour, IDataObject<Alien>
{
    [SerializeField] List<Renderer> bodyRenderers;
    [SerializeField] List<Renderer> eyeRenderers;

    public Vector2 Position => transform.position.XZ2XY();

    public Alien DataObject { get; set; }

    public delegate void PlayerInteractEvent(AlienObj alienObj);
    public static PlayerInteractEvent OnPlayerInteract;

    private static float m_distanceFromPlayer = 8;

    private Animator m_animator;

    private bool m_playerNear;

    void Start()
    {
        //StartCoroutine(BlinkRoutine());

        m_animator = GetComponent<Animator>();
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

    public void Setup(Alien dataObj)
    {
        DataObject = dataObj;

        name = "(Alien)" + DataObject.Name;

        MaterialPropertyBlock block = new MaterialPropertyBlock();

        // setup body
        foreach (Renderer r in bodyRenderers)
        {
            r.GetPropertyBlock(block);
            block.SetColor("_Color", AlienColourHelper.Instance.GetProceeduralColour(DataObject.ColourId));
            r.SetPropertyBlock(block);
        }

        // setup eyes
        foreach (Renderer r in eyeRenderers)
        {
            r.GetPropertyBlock(block);
            block.SetColor("_Colour", Color.black);
            r.SetPropertyBlock(block);
        }
    }

    public virtual void DoWaveAnim()
    {
        m_animator.SetTrigger("Wave");
    }

    protected virtual IEnumerator BlinkRoutine()
    {
        // setup sequence before and just repeat it later
        Sequence seq = DOTween.Sequence();

        IEnumerable<Transform> eyeTrans = eyeRenderers.Select(r => r.transform);
        foreach (Transform t in eyeTrans)
        {
            seq.Insert(
                0,
                t.DOScaleY(0, 0.1f)
            );
            seq.Insert(
                0.1f,
                t.DOScaleY(1, 0.1f)
            );
        }
        
        while (true)
        {
            seq.Play();

            yield return new WaitForSeconds(Random.Range(3f, 7f));

            seq.Restart();
        }
    }

    private void OnPlayerLocationUpdate(Vector2 position)
    {
        m_playerNear = Vector2.SqrMagnitude(position - Position) < GameDataManager.Instance.Data.alienInteractableWithinRadius * GameDataManager.Instance.Data.alienInteractableWithinRadius;
    }

    private void OnMouseUpAsButton()
    {
        if (ViewManager.Instance.CurrentView == View.GAME)
        {
            if (m_playerNear)
            {
                OnPlayerInteract?.Invoke(this);
                return;
            }
        }

        DoWaveAnim();
    }
}