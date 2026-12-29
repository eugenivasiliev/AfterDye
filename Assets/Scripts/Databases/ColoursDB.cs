using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <remarks>
/// Accessed with <b>starting index 1</b>.
/// Access colours using positive-negative pairs: e.g. colour 1 is opposite to colour -1.
/// </remarks>
[CreateAssetMenu(fileName = "ColoursDB", menuName = "Scriptable Objects/ColoursDB")]
public class ColoursDB : ScriptableObject
{
    public static int ColourCount = 0;

    void OnValidate()
    {
        ColourCount = colourModes[0].Colours.List.Count;
    }

    [Serializable]
    public struct ColourPair
    {
        public Color colour;
        public Color opposite;
        public Color? this[int index]
        {
            get
            {
                switch(index)
                {
                    case 1: return colour;
                    case -1: return opposite;
                    default:
                    #if UNITY_EDITOR
                        Debug.LogError("Invalid index at ColourPair access!");
                    #endif
                        return null;
                }
            }
        }
    }
    [SerializeField] private List<ColourPair> colours;
    public Color? this[int index] 
    {
        get
        {
            try
            {
                return colours[Mathf.Abs(index) - 1][(int)Mathf.Sign(index)];
            } 
            catch
            {
            #if UNITY_EDITOR
                Debug.LogError("Out of range exception at ColourDB access!");
            #endif
                return null;
            }
        }
    }
    public List<ColourPair> List => colours;
    public int ColourPairCount => colours.Count;
    //public int ColourCount => 2 * ColourPairCount;

    [Header("New Properties")]
    [field: SerializeField] public List<ColourMode> colourModes { get; private set; }

    public bool GetColourIndex(Color colour, out int colourIndex)
    {
        colourIndex = 0;
        for(int i = 0; i < colours.Count; ++i)
        {
            if(colours[i].colour == colour) {
                colourIndex = i + 1;
                return true;
            }
            if(colours[i].opposite == colour) {
                colourIndex = -(i + 1);
                return true;
            }
        }
        return false;
    }

    [Serializable]
    public struct ColourMode
    {
        public string Name;
        public Colours Colours;
    }

    [Serializable]
    public struct Colours
    {
        public List<Colour> List;
    }

    [Serializable]
    public struct Colour
    {
        public enum Type
        {
            SPRITE,
            COLOUR
        }

        public Type type;
        public Texture2D texture;
        public Color colour;
        public Texture2D GetTexture()
        {
            switch(type)
            {
                case Type.SPRITE:
                    return this.texture;
                case Type.COLOUR:
                    //TODO: Make this happen on edit
                    texture = new Texture2D(64, 64); //Pending const
                    texture.SetPixels(0, 0, texture.width, texture.height, Enumerable.Repeat(colour, texture.width * texture.height).ToArray());
                    texture.Apply();
                    return texture;
                default:
                #if UNITY_EDITOR
                    Debug.LogError("Colour Texture type not implemented!");
                #endif
                    return null;
            }
        }
    }
}
