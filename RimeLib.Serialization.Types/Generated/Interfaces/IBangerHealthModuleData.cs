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

/// <summary>BangerHealthModuleData, in Havana, Warsaw.</summary>
public interface IBangerHealthModuleData : IGameComponentData
{
	/// <summary>In Havana, Warsaw.</summary>
	float Health { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IMaterialDecl MaterialPair { get; set; }
}
