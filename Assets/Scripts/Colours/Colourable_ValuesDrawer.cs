using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

[CustomPropertyDrawer(typeof(Colourable.Values))]
public class Colourable_ValuesDrawer : PropertyDrawer
{
    private readonly PropertyDrawerUtility.ConditionalProperty rendererType = new PropertyDrawerUtility.ConditionalProperty(
        new Dictionary<int, (string propertyRelative, string label)>
        {
            {(int)Colourable.Values.Type.SPRITE_RENDERER, ("sr", "Sprite Renderer")},
            {(int)Colourable.Values.Type.RAW_IMAGE, ("rawImage", "Raw Image")}
        }
    );
    private readonly int propertyCount = 3;

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label) =>
        PropertyDrawerUtility.StandardHeight(property, label, propertyCount);

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        float totalHeight = 0;

        PropertyDrawerUtility.AddSlider<int>(property, position, "index", "Index", 0, ColoursDB.ColourCount - 1, ref totalHeight);

        PropertyDrawerUtility.AddProperty(property, position, "type", "Type", ref totalHeight);

        SerializedProperty type = property.FindPropertyRelative("type");
        rendererType.AddProperty(property, position, type.enumValueIndex, ref totalHeight);
    }
}
