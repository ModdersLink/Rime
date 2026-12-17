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

/// <summary>PhysicsDebugSettings, in Venice, Warsaw.</summary>
public interface IPhysicsDebugSettings : IDataContainer
{
	/// <summary>In Venice, Warsaw.</summary>
	bool DebugHingeConstraints { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint TimingRecursionDepth { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool UsePhysicsCpuTimers { get; set; }
}
