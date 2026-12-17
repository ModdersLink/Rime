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

/// <summary>TabletCommanderScoreBoardData, in Warsaw.</summary>
public interface ITabletCommanderScoreBoardData : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	ushort Deaths { get; set; }
	/// <summary>In Warsaw.</summary>
	uint Id { get; set; }
	/// <summary>In Warsaw.</summary>
	ushort Kills { get; set; }
	/// <summary>In Warsaw.</summary>
	ushort Rank { get; set; }
	/// <summary>In Warsaw.</summary>
	uint Score { get; set; }
}
