using System;
using UnityEngine;

//Ref utile: https://discussions.unity.com/t/how-to-serialize-a-custom-class/925263
[Serializable]
public class CollectiblePoolEntry
{
    public Collectible prefab;
    public int amount;
}