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

/// <summary>SquadMovementSettings, in Havana, Warsaw.</summary>
public interface ISquadMovementSettings : IDataContainer
{
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ICoverQueryData> AlertedCoverQuery { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float CoverCompromisedTimer { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ICoverControlSettings> CoverSettings { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ICoverQueryData> FriendlyAreaCoverQuery { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ICoverQueryData> IdleCoverQuery { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool InvalidateOpenCoverIfAlerted { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MaxAcceptableDistanceToHuman { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MaxAcceptableHeightDifferenceToHuman { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IMoveSettings> MoveSettings { get; set; }
}
