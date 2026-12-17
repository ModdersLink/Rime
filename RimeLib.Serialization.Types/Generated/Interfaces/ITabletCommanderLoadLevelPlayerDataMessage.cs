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

/// <summary>TabletCommanderLoadLevelPlayerDataMessage, in Warsaw.</summary>
public interface ITabletCommanderLoadLevelPlayerDataMessage : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	List<ITabletCommanderPlayerData> PlayerData { get; set; }
}
