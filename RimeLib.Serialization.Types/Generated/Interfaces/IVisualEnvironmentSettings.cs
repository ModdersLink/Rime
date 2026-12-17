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

/// <summary>VisualEnvironmentSettings, in Venice, Warsaw.</summary>
public interface IVisualEnvironmentSettings : IDataContainer
{
	/// <summary>In Warsaw.</summary>
	bool DrawOnlyVisibleStats { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawStats { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float SunRotationX { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float SunRotationY { get; set; }
}
