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

/// <summary>SquadDeployMapPackData, in Warsaw.</summary>
public interface ISquadDeployMapPackData : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	string License { get; set; }
	/// <summary>In Warsaw.</summary>
	SquadDeployMapPack MapPack { get; set; }
	/// <summary>In Warsaw.</summary>
	string MapPackDisplayName { get; set; }
	/// <summary>In Warsaw.</summary>
	BFModMask MapPackModIndex { get; set; }
	/// <summary>In Warsaw.</summary>
	List<ISquadDeployGameModeData> SupportedGameModes { get; set; }
}
