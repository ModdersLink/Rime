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

/// <summary>TabletCommanderObjective, in Warsaw.</summary>
public interface ITabletCommanderObjective : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	byte ActionType { get; set; }
	/// <summary>In Warsaw.</summary>
	bool Blink { get; set; }
	/// <summary>In Warsaw.</summary>
	TeamId CapturingTeamId { get; set; }
	/// <summary>In Warsaw.</summary>
	TeamId ControllingTeamId { get; set; }
	/// <summary>In Warsaw.</summary>
	bool IsControlled { get; set; }
	/// <summary>In Warsaw.</summary>
	string LocationTextSid { get; set; }
	/// <summary>In Warsaw.</summary>
	uint ObjectiveId { get; set; }
	/// <summary>In Warsaw.</summary>
	string ObjectiveName { get; set; }
	/// <summary>In Warsaw.</summary>
	TabletCommanderObjectiveType ObjectiveType { get; set; }
	/// <summary>In Warsaw.</summary>
	byte ProgressValue { get; set; }
	/// <summary>In Warsaw.</summary>
	short ProgressVelocity { get; set; }
	/// <summary>In Warsaw.</summary>
	ushort X { get; set; }
	/// <summary>In Warsaw.</summary>
	ushort Y { get; set; }
}
