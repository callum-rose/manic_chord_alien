using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IDataObject<T> {

    T DataObject { get; set; }

    void Setup(T dataObj);
}
