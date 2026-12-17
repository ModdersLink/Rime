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

/// <summary>VoiceOverIntervalNode, in Havana, Venice, Warsaw.</summary>
public interface IVoiceOverIntervalNode : IVoiceOverExpressionNode
{
	CtrRef<IVoiceOverValue> False { get; set; }
	CtrRef<IVoiceOverInterval> Interval { get; set; }
	CtrRef<IVoiceOverValue> Time { get; set; }
	CtrRef<IVoiceOverValue> True { get; set; }
}
