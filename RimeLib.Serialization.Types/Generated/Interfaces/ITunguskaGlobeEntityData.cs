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

/// <summary>TunguskaGlobeEntityData, in Warsaw.</summary>
public interface ITunguskaGlobeEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Warsaw.</summary>
	float CameraFovResult { get; set; }
	/// <summary>In Warsaw.</summary>
	LinearTransform CameraTransformResult { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Warsaw.</summary>
	LinearTransform GlobeCenter { get; set; }
	/// <summary>In Warsaw.</summary>
	float GlowIntensity { get; set; }
	/// <summary>In Warsaw.</summary>
	float InCameraFov { get; set; }
	/// <summary>In Warsaw.</summary>
	Realm Realm { get; set; }
}
