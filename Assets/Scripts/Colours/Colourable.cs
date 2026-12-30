using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class Colourable : MonoBehaviour
{
    [field: SerializeField] public Values values { get; private set; }

    void Update()
    {
        values.material.SetTexture("_Tex", DataBase.Instance.Colours.colourModes[0].Colours[values.index].GetTexture());
    }

    [Serializable]
    public class Values
    {
        public enum Type : int
        {
            SPRITE_RENDERER = 0,
            RAW_IMAGE = 1
        }

        public int index;
        public Type type;
        public SpriteRenderer sr;
        public RawImage rawImage;

        public Material material { 
            get
            {
                switch(type)
                {
                    case Type.SPRITE_RENDERER:
                        return sr.material;
                    case Type.RAW_IMAGE:
                        return rawImage.material;
                    default:
                        return null;
                }
            }
        }
    }
}