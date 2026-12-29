using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class TextureColourTest : MonoBehaviour
{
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


    [SerializeField] private Values values;

    void Update()
    {
        values.material.SetTexture("_Tex", DataBase.Instance.Colours.colourModes[0].Colours.List[values.index].GetTexture());
    }
}


[CustomPropertyDrawer(typeof(TextureColourTest.Values))]
public class TextureColourTest_ValuesDrawer : PropertyDrawer
{
    // Draw the property inside the given rect
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        float totalHeight = 0;

        SerializedProperty index = property.FindPropertyRelative("index");
        var indexRect = new Rect(position.x, position.y + totalHeight, position.width, EditorGUI.GetPropertyHeight(index));
        EditorGUI.IntSlider(indexRect, index, 0, ColoursDB.ColourCount - 1, new GUIContent("Index"));
        //EditorGUI.PropertyField(indexRect, index, new GUIContent("Index"));
        totalHeight += indexRect.height;

        SerializedProperty type = property.FindPropertyRelative("type");
        var typeRect = new Rect(position.x, position.y + totalHeight, position.width, EditorGUI.GetPropertyHeight(type));
        EditorGUI.PropertyField(typeRect, type, new GUIContent("Type"));
        totalHeight += typeRect.height;

        switch(type.enumValueIndex)
        {
            case (int)TextureColourTest.Values.Type.SPRITE_RENDERER:
                SerializedProperty sr = property.FindPropertyRelative("sr");
                var srRect = new Rect(position.x, position.y + totalHeight, position.width, EditorGUI.GetPropertyHeight(sr));
                EditorGUI.PropertyField(srRect, sr, new GUIContent("Sprite Renderer"));
                totalHeight += srRect.height;
                break;

            case (int)TextureColourTest.Values.Type.RAW_IMAGE:
                SerializedProperty rawImage = property.FindPropertyRelative("rawImage");
                var rawImageRect = new Rect(position.x, position.y + totalHeight, position.width, EditorGUI.GetPropertyHeight(rawImage));
                EditorGUI.PropertyField(rawImageRect, rawImage, new GUIContent("Raw Image"));
                totalHeight += rawImageRect.height;
                break;

            default:
                break;
        }
    }

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        float totalHeight = EditorGUI.GetPropertyHeight (property, label, true) + EditorGUIUtility.standardVerticalSpacing;
        totalHeight += 3 * EditorGUIUtility.singleLineHeight;

        return totalHeight;
    }
}
