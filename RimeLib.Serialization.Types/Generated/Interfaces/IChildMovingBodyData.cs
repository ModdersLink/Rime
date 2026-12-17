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

/// <summary>ChildMovingBodyData, in Venice, Warsaw.</summary>
public interface IChildMovingBodyData : ILinearMovingBodyData
{
	/// <summary>In Venice, Warsaw.</summary>
	float InputDelay { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool IsOneShotInput { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float Speed { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float TriggerImpulse { get; set; }
}
