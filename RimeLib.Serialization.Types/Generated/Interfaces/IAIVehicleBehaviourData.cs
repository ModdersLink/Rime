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

/// <summary>AIVehicleBehaviourData, in Venice, Warsaw.</summary>
public interface IAIVehicleBehaviourData : IDataContainer
{
	/// <summary>In Venice.</summary>
	List<string> Behaviours { get; set; }
	/// <summary>In Venice.</summary>
	List<string> Controls { get; set; }
	/// <summary>In Venice.</summary>
	List<string> Goals { get; set; }
	/// <summary>In Venice.</summary>
	List<IIntentData> Intents { get; set; }
	/// <summary>In Venice.</summary>
	string Name { get; set; }
}
