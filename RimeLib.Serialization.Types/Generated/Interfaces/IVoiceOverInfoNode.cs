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

/// <summary>VoiceOverInfoNode, in Havana, Venice, Warsaw.</summary>
public interface IVoiceOverInfoNode : IVoiceOverExpressionNode
{
	CtrRef<IVoiceOverObject> ExpectedType { get; set; }
	CtrRef<IVoiceOverNamedValue> Field { get; set; }
	CtrRef<IVoiceOverValue> Value { get; set; }
}
