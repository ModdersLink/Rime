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

/// <summary>PlayerOrderTrackerData, in Venice.</summary>
public interface IPlayerOrderTrackerData : IHudTrackerData
{
	/// <summary>In Venice.</summary>
	UIHudIcon AttackIcon { get; set; }
	/// <summary>In Venice.</summary>
	UIHudIcon DefendIcon { get; set; }
	/// <summary>In Venice.</summary>
	UIHudIcon MoveToIcon { get; set; }
}
