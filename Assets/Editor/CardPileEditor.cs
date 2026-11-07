using UnityEditor;

[CustomEditor(typeof(CardPile))]
public class CardPileEditor : Editor
{
    public override void OnInspectorGUI()
    {
        serializedObject.Update();
        
        //EditorGUILayout.PropertyField(serializedObject.FindProperty("cardPrefab"));
        
        SerializedProperty cardsAmount = serializedObject.FindProperty("cardsAmount");
        EditorGUILayout.PropertyField(cardsAmount);
        
        SerializedProperty padding = serializedObject.FindProperty("padding");
        EditorGUILayout.PropertyField(padding);

        
        bool isRandom = cardsAmount.enumValueIndex == 0;

        using (new EditorGUI.DisabledScope(isRandom))
        {
            EditorGUILayout.PropertyField(serializedObject.FindProperty("numberOfCards"));
        }

        using (new EditorGUI.DisabledScope(!isRandom))
        {
            EditorGUILayout.PropertyField(serializedObject.FindProperty("randomNumberOfCards"));
        }

        serializedObject.ApplyModifiedProperties();
    }
}
