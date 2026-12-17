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

/// <summary>BFFlankingCorridorEntityData, in Warsaw.</summary>
public interface IBFFlankingCorridorEntityData : IBFParameterWithShapeEntityData
{
	/// <summary>In Warsaw.</summary>
	int AdvanceCount { get; set; }
	/// <summary>In Warsaw.</summary>
	float AdvanceInterval { get; set; }
	/// <summary>In Warsaw.</summary>
	bool AllowLeavingFlankingCorridor { get; set; }
	/// <summary>In Warsaw.</summary>
	float HumanTargetDistance { get; set; }
}
