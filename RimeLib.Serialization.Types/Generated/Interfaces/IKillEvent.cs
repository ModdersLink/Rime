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

/// <summary>KillEvent, in Venice, Warsaw.</summary>
public interface IKillEvent : IMetricEvent
{
	/// <summary>In Venice, Warsaw.</summary>
	Vec3 Position { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float Time { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	ulong VictimId { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Vec3 VictimPosition { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string Weapon { get; set; }
}
