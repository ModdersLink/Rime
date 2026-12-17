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

/// <summary>VoiceOverDistanceNode, in Havana, Venice, Warsaw.</summary>
public interface IVoiceOverDistanceNode : IVoiceOverExpressionNode
{
	CtrRef<IVoiceOverValue> Distance { get; set; }
	CtrRef<IVoiceOverValue> False { get; set; }
	VoiceOverCompareExpressionType Operation { get; set; }
	CtrRef<IVoiceOverValue> True { get; set; }
}
