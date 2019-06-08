using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using System;

/// <summary>
/// Pool class for GameObjects. Auto activates and deactivates GameObjects. 
/// Unlike the Pool class, this does not require object to implement IPoolable. 
/// Nothing will be changed on the object when put in and taken from the pool.
/// Pool should generally be set to unexpandable if it will contain different GameObjects
/// </summary>
public class GameObjectPool
{
	// List of items in pool
	List<GameObject> pool;
	// List of items that have been, but are not currently, in the pool
	//List<T> notPool;
	// Reference to initial gameobject that will be cloned on pool expansion
	GameObject modelObj;
	// Number of objects the pool has instantiated
	int numCreated;
	// Parent gameobject to contain all pooled items
	Transform parent;
	// Name of objects in pool
	string nameT;

	PoolType type = PoolType.RANDOM;

	// Main transform that all the pools will be a child of
	static Transform mainTranform;

	public static Transform MainTranform
	{
		get {
			if (mainTranform == null)
			{
				mainTranform = new GameObject("GameObject Pool Container").transform;
                DontDestroyOnLoadManager.DontDestroy(mainTranform.gameObject);
			}
			return mainTranform;
		}
	}

	/// <summary>
	/// Gets the number of GameObjects in the pool
	/// </summary>
	public int Size
	{
		get { return pool.Count; }
	}

	/// <summary>
	/// Initializes a new instance of the BasicPool class.
	/// </summary>
	public GameObjectPool(string name, GameObject obj)
	{
		//set expandable
		type = PoolType.EXPANDABLE;
		//save reference to gameobject
		this.modelObj = obj;

		Init(name);
	}

	public GameObjectPool(string name, bool isRandom = true)
	{
		type = isRandom ? PoolType.RANDOM : PoolType.NORMAL;

		Init(name);
	}

	void Init(string name)
	{
		pool = new List<GameObject>();
		//notPool = new List<T>();

		parent = new GameObject().transform;
		parent.name = name;

		// Put parent into main
		parent.SetParent(MainTranform);

		// nameT is the first word in name
		nameT = name.Split(' ')[0];
		// So that the pool is saved between scenes
		DontDestroyOnLoadManager.DontDestroy(parent.gameObject);
	}

	/// <summary>
	/// Put an item into the pool.
	/// </summary>
	public void Put(GameObject obj)
	{
		obj.transform.SetParent(parent);
		// Put item in pool
		pool.Add(obj);

		// Deactivate the attached gameobject
		obj.SetActive(false);
	}

	/// <summary>
	/// Take an object from the pool.
	/// </summary>
	public GameObject Take()
	{
		GameObject obj;
		// If pool is empty consider creating a new object
		if (pool.Count == 0)
		{
			// If pool is able to expand, clone and return the model object
			if (type == PoolType.EXPANDABLE)
			{
				GameObject gameObj = UnityEngine.Object.Instantiate(modelObj);
				gameObj.name = nameT + " " + numCreated;
				numCreated++;

				obj = gameObj;
			}
			else
				throw new Exception("Pool is empty and is not set to be expandable. Use 'SetExpandable' method.");
		}
		else
		{
			// Random index
			int itemIndex = type == PoolType.RANDOM ? UnityEngine.Random.Range(0, pool.Count) : 0;
			// Take object out of pool and return it
			obj = pool[itemIndex];
			// Remove item from the pool so it can't be retaken
			pool.RemoveAt(itemIndex);

			// Activate object
			obj.gameObject.SetActive(true);
			// Take out of parent object
			obj.transform.SetParent(null);
		}

		return obj;
	}
}