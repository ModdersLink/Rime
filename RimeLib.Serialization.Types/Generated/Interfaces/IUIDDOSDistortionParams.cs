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

/// <summary>UIDDOSDistortionParams, in Havana.</summary>
public interface IUIDDOSDistortionParams : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	float MaxAlpha { get; set; }
	/// <summary>In Havana.</summary>
	Vec2 MaxOffset { get; set; }
	/// <summary>In Havana.</summary>
	Vec2 MaxScale { get; set; }
	/// <summary>In Havana.</summary>
	float MinAlpha { get; set; }
	/// <summary>In Havana.</summary>
	Vec2 MinOffset { get; set; }
	/// <summary>In Havana.</summary>
	Vec2 MinScale { get; set; }
}
