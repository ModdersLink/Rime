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

/// <summary>GameConfigurationContentMapping, in Havana, Warsaw.</summary>
public interface IGameConfigurationContentMapping : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	List<string> Content { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string License { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	GamePlatform Platform { get; set; }
}
