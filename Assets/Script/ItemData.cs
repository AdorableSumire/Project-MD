using UnityEngine;

[CreateAssetMenu(menuName = "Game/Item")]
public class ItemData : ScriptableObject
{
    public string id;  // do not remove
    public string displayname;
    [TextArea] public string description;
    public Sprite icon;
    public int maxStack = 99;
}
