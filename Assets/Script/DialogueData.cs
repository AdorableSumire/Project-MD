using UnityEngine;

[CreateAssetMenu(menuName = "Game/Dialogue")]
public class DialogueData : ScriptableObject
{
    public CharacterData speaker;
    [TextArea] public string[] lines;
}