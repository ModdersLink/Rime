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

/// <summary>HealerData, in Venice.</summary>
public interface IHealerData : IEbxSerializable
{
	/// <summary>In Venice.</summary>
	float HealingTime { get; set; }
	/// <summary>In Venice.</summary>
	float Health { get; set; }
	/// <summary>In Venice.</summary>
	float PickUpDelay { get; set; }
	/// <summary>In Venice.</summary>
	float Radius { get; set; }
}
