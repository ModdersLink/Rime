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

/// <summary>SprintSettings, in Havana, Warsaw.</summary>
public interface ISprintSettings : IDataContainer
{
	/// <summary>In Havana, Warsaw.</summary>
	float StartSprintingThreshold { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float StopSprintingThreshold { get; set; }
}
