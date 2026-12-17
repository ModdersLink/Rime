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

/// <summary>VoiceOverConstantNode, in Havana, Venice, Warsaw.</summary>
public interface IVoiceOverConstantNode : IVoiceOverExpressionNode
{
	CtrRef<IVoiceOverConstantValue> Source { get; set; }
	CtrRef<IVoiceOverValue> Value { get; set; }
}
