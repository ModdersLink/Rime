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

/// <summary>SoundReflectionLocationQueryEntityData, in Havana.</summary>
public interface ISoundReflectionLocationQueryEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana.</summary>
	bool EnableDebugDraw { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana.</summary>
	float QueryRadius { get; set; }
	/// <summary>In Havana.</summary>
	float QueryTime { get; set; }
	/// <summary>In Havana.</summary>
	Realm Realm { get; set; }
	/// <summary>In Havana.</summary>
	float ReflectionGainClose { get; set; }
	/// <summary>In Havana.</summary>
	float ReflectionGainCloseDistance { get; set; }
	/// <summary>In Havana.</summary>
	float ReflectionGainFar { get; set; }
	/// <summary>In Havana.</summary>
	float ReflectionGainFarDistance { get; set; }
	/// <summary>In Havana.</summary>
	LinearTransform SourceTransform { get; set; }
}
