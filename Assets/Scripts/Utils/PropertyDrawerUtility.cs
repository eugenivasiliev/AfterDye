using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public static class PropertyDrawerUtility
{
    public static float StandardHeight(SerializedProperty property, GUIContent label, int propertyCount, bool includeLabel = false)
    {

        float totalHeight = propertyCount * EditorGUIUtility.singleLineHeight;
        if(includeLabel) totalHeight += EditorGUI.GetPropertyHeight (property, label, true) + EditorGUIUtility.standardVerticalSpacing;
        return totalHeight;
    }

    public static void AddProperty(SerializedProperty property, Rect position, string propertyRelative, string label, ref float totalHeight)
    {
        SerializedProperty relative = property.FindPropertyRelative(propertyRelative);
        var rect = new Rect(position.x, position.y + totalHeight, position.width, EditorGUI.GetPropertyHeight(relative));
        EditorGUI.PropertyField(rect, relative, new GUIContent(label));
        totalHeight += rect.height;
    }

    public static void AddSlider<T>(SerializedProperty property, Rect position, string propertyRelative, string label, T min, T max, ref float totalHeight)
    {
        SerializedProperty relative = property.FindPropertyRelative(propertyRelative);
        var rect = new Rect(position.x, position.y + totalHeight, position.width, EditorGUI.GetPropertyHeight(relative));
        if((min is int minI) && (max is int maxI)) EditorGUI.IntSlider(rect, relative, minI, maxI, new GUIContent(label));
        if((min is float minF) && (max is float maxF)) EditorGUI.Slider(rect, relative, minF, maxF, new GUIContent(label));
        totalHeight += rect.height;
    }

    public struct ConditionalProperty
    {
        public Dictionary<int, (string propertyRelative, string label)> map;
        public ConditionalProperty(Dictionary<int, (string propertyRelative, string label)> map)
        {
            this.map = map;
        }

        public void AddProperty(SerializedProperty property, Rect position, int value, ref float totalHeight) =>
            PropertyDrawerUtility.AddProperty(property, position, map[value].propertyRelative, map[value].label, ref totalHeight);
    }
}
