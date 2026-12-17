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

/// <summary>VoiceOverCompareNode, in Havana, Venice, Warsaw.</summary>
public interface IVoiceOverCompareNode : IVoiceOverExpressionNode
{
	CtrRef<IVoiceOverValue> False { get; set; }
	VoiceOverCompareExpressionType Operation { get; set; }
	CtrRef<IVoiceOverValue> True { get; set; }
}
