// RipFix: stop the "Unrecognized InputUpdateType: Editor" error flood (editor only).
//
// The project uses the shipped game's Unity.InputSystem.dll, which is a player build: its
// editor-only code was stripped. Unity's editor still asks it to process "Editor" input updates,
// and the player build throws ArgumentException for every one (hundreds per second).
//
// This wraps Unity's native "should this input update run?" callback so Editor-type updates are
// skipped. Game input in Play mode uses the normal Dynamic/Fixed updates and is not affected.
// It re-applies when the editor loads, every editor frame, and at the start of Play mode
// (the Input System re-registers its callbacks then). Unity's types here are internal, so this
// uses reflection. Compiled into the editor only; builds are unaffected.
#if UNITY_EDITOR
using System;
using System.Linq.Expressions;
using System.Reflection;
using UnityEngine;

[UnityEditor.InitializeOnLoad]
public static class RipFixInputSystemEditorUpdates
{
    static FieldInfo s_Field;
    static PropertyInfo s_Property;
    static Delegate s_Wrapper;
    static Type s_DelegateType;
    static Type s_EnumType;
    static int s_EditorBit;
    static bool s_Ready, s_Failed;

    static RipFixInputSystemEditorUpdates()
    {
        Apply();
        UnityEditor.EditorApplication.update += Apply;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void OnSubsystemRegistration() => Apply();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
    static void OnAfterAssembliesLoaded() => Apply();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void OnBeforeSceneLoad() => Apply();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void OnAfterSceneLoad() => Apply();

    static bool Init()
    {
        if (s_Ready) return true;
        if (s_Failed) return false;
        try
        {
            var nativeInput = Type.GetType("UnityEngineInternal.Input.NativeInputSystem, UnityEngine.InputModule");
            s_EnumType = Type.GetType("UnityEngineInternal.Input.NativeInputUpdateType, UnityEngine.InputModule");
            if (nativeInput == null || s_EnumType == null) { s_Failed = true; return false; }

            const BindingFlags flags = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
            s_Field = nativeInput.GetField("onShouldRunUpdate", flags);
            if (s_Field == null) s_Property = nativeInput.GetProperty("onShouldRunUpdate", flags);
            s_DelegateType = s_Field != null ? s_Field.FieldType : s_Property?.PropertyType;
            if (s_DelegateType == null) { s_Failed = true; return false; }

            s_EditorBit = Convert.ToInt32(Enum.Parse(s_EnumType, "Editor"));
            s_Ready = true;
            return true;
        }
        catch (Exception e)
        {
            s_Failed = true;
            Debug.LogWarning("[RipFix] Could not set up the Input System editor-update filter: " + e.Message);
            return false;
        }
    }

    static Delegate Get() => s_Field != null ? (Delegate)s_Field.GetValue(null) : (Delegate)s_Property.GetValue(null);
    static void Set(Delegate d) { if (s_Field != null) s_Field.SetValue(null, d); else s_Property.SetValue(null, d); }

    static void Apply()
    {
        if (!Init()) return;
        try
        {
            var current = Get();
            if (current != null && ReferenceEquals(current, s_Wrapper)) return;

            // updateType => ((int)updateType & EditorBit) != 0 ? false : (inner == null || inner(updateType))
            var p = Expression.Parameter(s_EnumType, "updateType");
            Expression isEditor = Expression.NotEqual(
                Expression.And(Expression.Convert(p, typeof(int)), Expression.Constant(s_EditorBit)),
                Expression.Constant(0));
            Expression innerCall = current == null
                ? (Expression)Expression.Constant(true)
                : Expression.Invoke(Expression.Constant(current, s_DelegateType), p);
            var body = Expression.Condition(isEditor, Expression.Constant(false), innerCall);
            s_Wrapper = Expression.Lambda(s_DelegateType, body, p).Compile();
            Set(s_Wrapper);
        }
        catch (Exception e)
        {
            s_Failed = true;
            Debug.LogWarning("[RipFix] Input System editor-update filter failed: " + e.Message);
        }
    }
}
#endif
