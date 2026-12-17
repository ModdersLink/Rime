///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System.Collections.Generic;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;

namespace RimeLib.Serialization.Types;

/// <summary>AlternateCameraViewData, in Havana, Venice, Warsaw.</summary>
public interface IAlternateCameraViewData : IDataContainer
{
	bool AllowFieldOfViewScaling { get; set; }
	float BlackDuration { get; set; }
	bool FLIREnabled { get; set; }
	float FadeInDuration { get; set; }
	float FadeOutDuration { get; set; }
	bool FadeToBlack { get; set; }
	float FieldOfView { get; set; }
	float FovTransitionTime { get; set; }
	IHudData Hud { get; set; }
	IInputSuppressionData InputSuppression { get; set; }
	bool LockMeshToRenderView { get; set; }
	CtrRef<IObjectBlueprint> MaskMeshBlueprint { get; set; }
	CtrRef<IRigidMeshAsset> Mesh { get; set; }
	Vec3 MeshOffset { get; set; }
	/// <summary>In Warsaw.</summary>
	Vec3 MeshScale { get; set; }
	float ScreenExposureAreaScale { get; set; }
	bool ToggleViewChange { get; set; }
	/// <summary>In Warsaw.</summary>
	LinearTransform TransformModifier { get; set; }
	bool UseProfileOptionForToggleViewChange { get; set; }
	float WorldSpaceLockEfficiency { get; set; }
}
