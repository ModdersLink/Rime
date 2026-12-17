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

/// <summary>PositionEvaluationConstantData, in Venice.</summary>
public interface IPositionEvaluationConstantData : IAsset
{
	/// <summary>In Venice.</summary>
	float LeaderRandomPositionsRadius { get; set; }
	/// <summary>In Venice.</summary>
	float OwnRandomPositionsRadius { get; set; }
}
