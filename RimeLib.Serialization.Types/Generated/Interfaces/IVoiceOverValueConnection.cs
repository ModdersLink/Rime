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

/// <summary>VoiceOverValueConnection, in Havana, Venice, Warsaw.</summary>
public interface IVoiceOverValueConnection : IEbxSerializable
{
	CtrRef<IVoiceOverExpressionNode> TargetNode { get; set; }
	CtrRef<IVoiceOverValue> TargetValue { get; set; }
}
