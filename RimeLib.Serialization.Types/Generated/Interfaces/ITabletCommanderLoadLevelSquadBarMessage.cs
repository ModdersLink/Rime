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

/// <summary>TabletCommanderLoadLevelSquadBarMessage, in Warsaw.</summary>
public interface ITabletCommanderLoadLevelSquadBarMessage : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	List<byte> ActionTypes { get; set; }
	/// <summary>In Warsaw.</summary>
	uint PointsPerSegment { get; set; }
}
