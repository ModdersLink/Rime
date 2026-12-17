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

/// <summary>RegularCameraViewData, in Havana, Venice, Warsaw.</summary>
public interface IRegularCameraViewData : IEbxSerializable
{
	bool AllowFieldOfViewScaling { get; set; }
	bool FLIREnabled { get; set; }
	float FieldOfView { get; set; }
	IInputSuppressionData InputSuppression { get; set; }
	bool LockMeshToRenderView { get; set; }
	CtrRef<IObjectBlueprint> MaskMeshBlueprint { get; set; }
	CtrRef<IRigidMeshAsset> Mesh { get; set; }
	Vec3 MeshOffset { get; set; }
	/// <summary>In Warsaw.</summary>
	Vec3 MeshScale { get; set; }
	float ScreenExposureAreaScale { get; set; }
}
