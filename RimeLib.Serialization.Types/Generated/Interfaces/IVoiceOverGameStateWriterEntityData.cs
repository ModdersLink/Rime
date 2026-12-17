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

/// <summary>VoiceOverGameStateWriterEntityData, in Havana, Warsaw.</summary>
public interface IVoiceOverGameStateWriterEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana.</summary>
	bool BoolValue { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana.</summary>
	int IntValue { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string PropertyName { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Value { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 VectorValue { get; set; }
	/// <summary>In Havana.</summary>
	VoiceOverValueType VoiceOverValueType { get; set; }
}
