using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using CustomExtensions;
using Utils;
using DG.Tweening;
using System.Linq;

public class AlienObj : MonoBehaviour, IDataObject<Alien> {

    [SerializeField] List<Renderer> bodyRenderers;
    [SerializeField] List<Renderer> eyeRenderers;

    public Vector2 Position { get; set; }

    public Alien DataObject { get; set; }

    void Start()
    {
        //StartCoroutine(BlinkRoutine());
    }

    public void Setup(Alien dataObj)
    {
        DataObject = dataObj;

        Position = MercatorUtil.FromGlobeToXY(DataObject.coordinate);

        name = DataObject.Name;

        MaterialPropertyBlock block = new MaterialPropertyBlock();

        // setup body
        foreach (Renderer r in bodyRenderers)
        {
            r.GetPropertyBlock(block);
            block.SetColor("_Colour", DataObject.Colour);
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
}