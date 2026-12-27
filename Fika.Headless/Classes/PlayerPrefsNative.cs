using System;
using Il2CppInterop.Runtime;

namespace Fika.Headless.Classes;

/// <summary>
/// Sets PlayerPrefs without the interop wrapper, whose static constructor throws once SPT has hooked its icalls
/// </summary>
internal static unsafe class PlayerPrefsNative
{
    public static void SetInt(string key, int value)
    {
        var klass = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "PlayerPrefs");
        var method = IL2CPP.il2cpp_class_get_method_from_name(klass, "SetInt", 2);
        if (method == IntPtr.Zero)
        {
            throw new MissingMethodException("UnityEngine.PlayerPrefs", "SetInt");
        }

        var args = stackalloc IntPtr[2];
        args[0] = IL2CPP.ManagedStringToIl2Cpp(key);
        args[1] = (IntPtr)(&value);

        var exception = IntPtr.Zero;
        IL2CPP.il2cpp_runtime_invoke(method, IntPtr.Zero, (void**)args, ref exception);
        Il2CppException.RaiseExceptionIfNecessary(exception);
    }
}
