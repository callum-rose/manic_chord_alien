using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class DataObj<T> : MonoBehaviour {

	public T DataObject { get; set; }

    public virtual void Setup(T dataObj)
    {
        DataObject = dataObj;
    }

    public override string ToString()
    {
        return "Obj: " + DataObject;
    }
}
