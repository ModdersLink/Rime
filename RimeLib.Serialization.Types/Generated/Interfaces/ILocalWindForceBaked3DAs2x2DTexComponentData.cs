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

/// <summary>LocalWindForceBaked3DAs2x2DTexComponentData, in Warsaw.</summary>
public interface ILocalWindForceBaked3DAs2x2DTexComponentData : ILocalWindForceComponentBaseData
{
	/// <summary>In Warsaw.</summary>
	float Attenuation { get; set; }
	/// <summary>In Warsaw.</summary>
	float SizeX { get; set; }
	/// <summary>In Warsaw.</summary>
	float SizeY { get; set; }
	/// <summary>In Warsaw.</summary>
	float SizeZ { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<ITextureAsset> VolumeSliceZX { get; set; }
	/// <summary>In Warsaw.</summary>
	Vec3 VolumeSliceZXScale { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<ITextureAsset> VolumeSliceZY { get; set; }
	/// <summary>In Warsaw.</summary>
	Vec3 VolumeSliceZYScale { get; set; }
}
