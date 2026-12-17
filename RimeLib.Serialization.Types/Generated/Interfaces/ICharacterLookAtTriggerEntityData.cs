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

/// <summary>CharacterLookAtTriggerEntityData, in Havana, Warsaw.</summary>
public interface ICharacterLookAtTriggerEntityData : ITriggerEventEntityData, IDataBusPeer
{
	/// <summary>In Havana, Warsaw.</summary>
	bool CheckOcclusion { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float FOV { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MaxDistanceToObject { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MinDistanceToObject { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool StartTriggerLookingAt { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UseEntityDirection { get; set; }
}
