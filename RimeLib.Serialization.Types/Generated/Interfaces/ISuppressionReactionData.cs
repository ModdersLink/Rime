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

/// <summary>SuppressionReactionData, in Havana, Venice, Warsaw.</summary>
public interface ISuppressionReactionData : IEbxSerializable
{
	float SuppressionHighThreshold { get; set; }
	float SuppressionLowThreshold { get; set; }
	float SuppressionUIThreshold { get; set; }
}
