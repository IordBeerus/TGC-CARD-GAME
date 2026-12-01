// RipFix: holds a reference to the game's Text_ScriptableObject so it can be restored at runtime.
using UnityEngine;

public class RipFixTextSORef : ScriptableObject
{
    public Text_ScriptableObject textSO;
}
