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

/// <summary>GameRoleInformation, in Havana, Warsaw.</summary>
public interface IGameRoleInformation : IDataContainer
{
	/// <summary>In Havana, Warsaw.</summary>
	uint Capacity { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string RoleName { get; set; }
}
