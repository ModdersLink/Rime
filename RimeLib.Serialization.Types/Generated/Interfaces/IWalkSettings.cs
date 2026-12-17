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

/// <summary>WalkSettings, in Warsaw.</summary>
public interface IWalkSettings : IDataContainer
{
	/// <summary>In Warsaw.</summary>
	bool RequireLineOfSight { get; set; }
	/// <summary>In Warsaw.</summary>
	float StartWalkingDistance { get; set; }
	/// <summary>In Warsaw.</summary>
	float StopWalkingDistance { get; set; }
}
