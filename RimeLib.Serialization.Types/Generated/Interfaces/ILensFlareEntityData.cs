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

/// <summary>LensFlareEntityData, in Havana, Venice, Warsaw.</summary>
public interface ILensFlareEntityData : ISpatialEntityData
{
	/// <summary>In Havana.</summary>
	float AlphaScale { get; set; }
	bool DebugDrawOccluder { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float DepthBias { get; set; }
	List<ILensFlareElement> Elements { get; set; }
	bool HalfRes { get; set; }
	float OccluderSize { get; set; }
	/// <summary>In Havana.</summary>
	Vec4 ShaderParam0 { get; set; }
	/// <summary>In Havana.</summary>
	Vec4 ShaderParam1 { get; set; }
	/// <summary>In Havana.</summary>
	Vec4 ShaderParam2 { get; set; }
	/// <summary>In Havana.</summary>
	Vec4 ShaderParam3 { get; set; }
	/// <summary>In Havana.</summary>
	float SizeScale { get; set; }
	bool Visible { get; set; }
}
