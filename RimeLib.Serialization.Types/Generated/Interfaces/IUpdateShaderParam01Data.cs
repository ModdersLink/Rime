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

/// <summary>UpdateShaderParam01Data, in Havana, Warsaw.</summary>
public interface IUpdateShaderParam01Data : IProcessorData
{
	/// <summary>In Havana, Warsaw.</summary>
	bool EnableRandomSpawnValue { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SpawnValueMax { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SpawnValueMin { get; set; }
}
