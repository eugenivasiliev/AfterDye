using System;
using System.Collections.Generic;
using UnityEngine;

public class VFXController : MonoBehaviour
{
    [Serializable]
    public struct VFX
    {
        public string Name;
        public GameObject Prefab;
    }

    [SerializeField] private List<VFX> vfxes = new List<VFX>();
    private Dictionary<string, VFX> vfxDict = new Dictionary<string, VFX>();

    void Start()
    {
        foreach(VFX vfx in vfxes)
            vfxDict.Add(vfx.Name, vfx);
    }

    public void InstantiateVFX(string name)
    {
        if(!vfxDict.ContainsKey(name))
        {
        #if UNITY_EDITOR
            Debug.LogError("VFX name doesn't exist!");
        #endif
            return;
        }
        Instantiate(vfxDict[name].Prefab, this.transform.position, Quaternion.identity);
    }
}
