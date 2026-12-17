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

/// <summary>GameModeInformation, in Havana, Venice, Warsaw.</summary>
public interface IGameModeInformation : IEbxSerializable
{
	bool AllowFallbackToDefault { get; set; }
	IGameModeSize DefaultSize { get; set; }
	GamePlatform Platform { get; set; }
	List<IGameModeSize> Sizes { get; set; }
}
