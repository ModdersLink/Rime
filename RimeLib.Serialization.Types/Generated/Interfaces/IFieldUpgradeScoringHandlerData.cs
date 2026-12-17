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

/// <summary>FieldUpgradeScoringHandlerData, in Havana, Warsaw.</summary>
public interface IFieldUpgradeScoringHandlerData : IScoringHandlerData
{
	/// <summary>In Havana.</summary>
	List<float> UnlockScores { get; set; }
}
