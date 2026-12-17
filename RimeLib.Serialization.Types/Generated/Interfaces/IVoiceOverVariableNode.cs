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

/// <summary>VoiceOverVariableNode, in Havana, Venice, Warsaw.</summary>
public interface IVoiceOverVariableNode : IVoiceOverExpressionNode
{
	CtrRef<IVoiceOverNamedValue> Source { get; set; }
	CtrRef<IVoiceOverValue> Value { get; set; }
}
