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

/// <summary>SoundReflectionLocationEntityData, in Havana.</summary>
public interface ISoundReflectionLocationEntityData : ISpatialEntityData, IDataBusPeer
{
	/// <summary>In Havana.</summary>
	bool EnableOnCreation { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana.</summary>
	float Gain { get; set; }
	/// <summary>In Havana.</summary>
	bool IsOmnidirectional { get; set; }
	/// <summary>In Havana.</summary>
	Realm Realm { get; set; }
	/// <summary>In Havana.</summary>
	float Reflectivity { get; set; }
}
