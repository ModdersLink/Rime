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

/// <summary>TabletCommanderScoringEventMessage, in Warsaw.</summary>
public interface ITabletCommanderScoringEventMessage : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	string Description { get; set; }
	/// <summary>In Warsaw.</summary>
	bool IsEnemyCommander { get; set; }
	/// <summary>In Warsaw.</summary>
	float RawScore { get; set; }
	/// <summary>In Warsaw.</summary>
	float Score { get; set; }
	/// <summary>In Warsaw.</summary>
	byte StatEvent { get; set; }
	/// <summary>In Warsaw.</summary>
	byte VisibilityType { get; set; }
}
