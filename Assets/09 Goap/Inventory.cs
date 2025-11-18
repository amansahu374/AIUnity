using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour {

	public int flourLevel = 5;
	public int breadLevel = 0;
	public int offset = 0;
	public string invName;
	
	void OnGUI()
	{
		GUI.Box(new Rect(0, 0 + offset, 100, 100), invName);
		GUI.Label(new Rect(10, 20 + offset, 100, 20), "Flour: " + flourLevel);
		GUI.Label(new Rect(10, 35 + offset, 100, 20), "Bread: " + breadLevel);
	}
}
