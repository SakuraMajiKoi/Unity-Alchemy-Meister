#nullable enable
using System;
using System.Collections.Generic;
using System.Reflection;
using Kamidori.Scripting;

namespace Kamidori.Runtime
{
// Compile owned Mono code during asset readiness; never invoke it or retain pointers.
// AOT backends already compile these methods before gameplay.
internal static class BattleCodePreparation
{
    private static readonly object Gate = new();
    private static bool prepared;
    private static readonly HashSet<Type> preparedPresentation=new();
    internal static int MethodCount { get; private set; }
    internal static double Milliseconds { get; private set; }
    private static int probeEffects;
    private static class ColdProbe
    {
        // No initializer: preparation must skip all types that have one.
        public static int Value() => probeEffects;
    }

    internal static void PreparePresentation(Type initializedOwner)
    {
#if ENABLE_MONO
        if(initializedOwner!=typeof(Kamidori.Legacy.Sys4RenderPreview)&&
            initializedOwner!=typeof(Kamidori.Legacy.Sys4GlyphRasterizer))
            throw new ArgumentException("Presentation preparation requires its initialized declaring class.",nameof(initializedOwner));
        lock(Gate)
        {
            if(!preparedPresentation.Add(initializedOwner))return;
            // Called from inside the declaring presentation class, after an
            // explicit field access initialized its owned immutable caches.
            // Never permit initializers on unrelated or nested declaring types.
            var watch=System.Diagnostics.Stopwatch.StartNew();
            PrepareType(initializedOwner,new HashSet<Type>(),true);
            Milliseconds+=watch.Elapsed.TotalMilliseconds;
        }
#endif
    }
    private sealed class ColdConstructorProbe
    {
        public ColdConstructorProbe() { probeEffects++; }
        public int Value() => probeEffects;
    }

    internal static void Prepare()
    {
#if ENABLE_MONO
        lock (Gate)
        {
            if (prepared) return;
            var watch = System.Diagnostics.Stopwatch.StartNew();
            var before = probeEffects;
            var probe = typeof(ColdProbe).GetMethod(nameof(ColdProbe.Value))!;
            _ = probe.MethodHandle.GetFunctionPointer();
            _ = typeof(ColdConstructorProbe).GetConstructors()[0].MethodHandle.GetFunctionPointer();
            if (probeEffects != before)
                throw new InvalidOperationException("Code preparation invoked an instance constructor.");
            var visited = new HashSet<Type>();
            foreach (var type in new[] { typeof(Sys4Vm), typeof(Sys4PreparedBattleMovieRuntime),
                typeof(WorkspaceMovieJournal), typeof(Sys4PreparedMovieLifecycle),
                typeof(Sys4PreparedMovieAudio), typeof(Sys4MovieAudioPolicy), typeof(Sys4RenderState),
                typeof(Sys4NativeMovieBridgeProbe) })
                PrepareType(type, visited);
            // Binding/pixel/timer/value records have separate declaring types.
            // Prepare owned scripting code too; the same initializer exclusion
            // applies. Reflection and compilation do not execute any VM handler.
            foreach(var type in typeof(Sys4Vm).Assembly.GetTypes())
                if(type.Namespace==typeof(Sys4Vm).Namespace)PrepareType(type,visited);
            watch.Stop();
            Milliseconds += watch.Elapsed.TotalMilliseconds;
            prepared = true;
        }
#endif
    }

#if ENABLE_MONO
    private static void PrepareType(Type type, HashSet<Type> visited,bool initializedOwner=false)
    {
        if (!visited.Add(type) || type.ContainsGenericParameters || type.TypeInitializer != null&&!initializedOwner) return;
        const BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic |
            BindingFlags.Static | BindingFlags.Instance | BindingFlags.DeclaredOnly;
        foreach (var method in type.GetMethods(flags))
            if (!method.IsAbstract && !method.ContainsGenericParameters && method.GetMethodBody() != null)
            {
                _ = method.MethodHandle.GetFunctionPointer();
                MethodCount++;
            }
        foreach (var constructor in type.GetConstructors(flags))
            if (!constructor.IsStatic && constructor.GetMethodBody() != null)
            {
                _ = constructor.MethodHandle.GetFunctionPointer();
                MethodCount++;
            }
        foreach (var nested in type.GetNestedTypes(BindingFlags.Public | BindingFlags.NonPublic))
            PrepareType(nested, visited);
    }
#endif
}
}
