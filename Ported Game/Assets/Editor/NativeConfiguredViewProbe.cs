using System;
using System.IO;
using UnityEngine;
using Kamidori.Vfs;
using Kamidori.Scripting;
namespace Kamidori.Editor
{
public static class NativeConfiguredViewProbe
{
    public static void Run()
    {
        var args=Environment.GetCommandLineArgs();var index=Array.IndexOf(args,"-nativeViewArtifacts");
        if(index<0||index+1>=args.Length)throw new InvalidOperationException("Owned artifact path required");
        var root=Directory.GetParent(Application.dataPath).Parent.FullName;
        var output=Path.GetFullPath(args[index+1]);
        if(!output.StartsWith(root+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase))throw new InvalidOperationException("Output outside workspace");
        RunAtOutput(root,output);
    }
    internal static void RunAtOutput(string root,string output)
    {
        Directory.CreateDirectory(output);
        NativeFiniteRotationTests.Run(Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeFiniteRotation244Verified/x86"),output);
        NativeMatrixBlendTests.Run(Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeMatrixBlend210Rational/x86"),output);
        NativeConfiguredViewTests.Run(output);
        NativeRecordMatrixTests.Run(output);
        NativeSpritePositionTests.Run(Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeSpritePosition238Verified/x86"),output);
        NativeRecordRegistryTests.Run(Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeRecordRegistry235Verified/x86"),output);
        NativeDividedSourceTests.Run(Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeDividedSource232/x86"),output);
        NativeSpriteBatchTests.Run(Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeSpriteTransform229Native/x86"),output);
        NativeSpriteGeometryTests.Run(Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeSpriteGeometry230/x86"),output);
        NativeSpriteTransformTests.Run(Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeSpriteTransform229Native/x86"),output);
        NativeSpriteClipTests.Run(Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeSpriteClip228/x86"),output);
        NativeAmbientWindowPivotTests.Run(Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeAmbientWindowPivot225/x86"),output);
        NativeRecordAmbientTests.Run(Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeRecordAmbient226ResetVerified/x86"),output);
        NativeRotationMathTests.Run(Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeRotationMath223NativeVerified/x86"),output);
        NativeRecordColorAtlasTests.Run(Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeRecordColorAtlas224/x86"),output);
        PreparedConfiguredViewTests.Run(output);
        PreparedWindowPivotHostTests.Run(output);
        var vfs=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
        NativeImageRgbaTests.Run(vfs,output);
        var currentFontSession=Path.Combine(output,"native-gdi-session");
        var currentFontFixture=Directory.Exists(currentFontSession)?Path.Combine(currentFontSession,"font"):Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeFont259Physical/x86");
        var currentMetricsFixture=Directory.Exists(currentFontSession)?Path.Combine(currentFontSession,"metrics"):Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeFontMetrics263Final/x86");
        NativeFontMetricsTests.Run(currentMetricsFixture,output);
        NativeFontLayoutTests.Run(Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeFontLayout271Verified/x86"),output);
        var rebuildFixture=Directory.Exists(currentFontSession)?Path.Combine(currentFontSession,"font-rebuild"):Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeFontRebuild272Verified/x86");
        NativeFontRebuildTests.Run(rebuildFixture,output);
        var catalogFixture=Directory.Exists(currentFontSession)?Path.Combine(currentFontSession,"font-catalog"):Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeFontCatalog273Checked/x86");
        NativeFontCatalogTests.Run(catalogFixture,output);
        var aspectFixture=Directory.Exists(currentFontSession)?Path.Combine(currentFontSession,"font-aspect"):Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeFontAspect276Checked2/x86");
        NativeFontAspectTests.Run(aspectFixture,output);
        var globalFontFixture=Directory.Exists(currentFontSession)?Path.Combine(currentFontSession,"font-global"):Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeFontGlobal278Checked/x86");
        NativeFontGlobalTests.Run(globalFontFixture,output);
        var completeFontFixture=Directory.Exists(currentFontSession)?Path.Combine(currentFontSession,"font-complete-layout"):Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeFontCompleteLayout279Checked/x86");
        NativeFontCompleteLayoutTests.Run(completeFontFixture,output);
        var directGlyphFixture=Directory.Exists(currentFontSession)?Path.Combine(currentFontSession,"direct-glyph"):Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeDirectGlyph282Verified/x86");
        NativeDecoratedGlyphCacheTests.Run(Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeDecoratedGlyphCache283Corrected/x86"),output);
        NativeDirectGlyphTests.Run(directGlyphFixture,output);
        NativeDirectTextAdvanceTests.Run(Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeDirectTextAdvance281Corrected/x86"),output);
        NativeFontHistoryTests.Run(Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeFontHistory280Checked/x86"),output);
        NativeFontBootstrapTests.Run(Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeFontBootstrap275Checked/x86"),output);
        NativeTextEllipseTests.Run(Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeTextEllipse268Final/x86"),output);
        NativeNumericTextTests.Run(Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeNumeric260Verified/x86"),output);
        NativeGlyphRasterTests.Run(Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeGlyphRaster257Final/x86"),output);
        NativeFontPreparationTests.Run(currentFontFixture,output);
        NativeFontPreparationTests.Run(currentFontFixture,output,true);
        NativeConfiguredViewPrefixTests.Run(vfs,Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeConfiguredView217Native/x86"),output);
        NativeSessionSaveTests.Run(vfs,output);
        NativeConfiguredViewVmTests.Run(Sys4Header.Parse(vfs.ReadAllBytes("BTL.BIN")),output);
        NativeMatrixMathTests.Run(Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeMatrixMath212/x86"),output);
        NativeWindowInitializationTests.Run(vfs,output);
        NativeWindowInitializationTests.Run(vfs,output,Sys4NativeWindowPrecision.Double53);
        NativeWindowGeometryTests.Run(Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeWindowPrecision219/x86"),output,Sys4NativeWindowPrecision.Double53);
        NativeWindowGeometryTests.Run(Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeWindowGeometry218Verified/x86"),output);
        NativeWindowPivotTests.Run(Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeWindowPivot215Verified/x86"),output);
        Debug.Log("PASS: Unity64 native weighted arithmetic and embedded configured view state");
    }
}
}



