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

/// <summary>VoiceOverGlobalConstantValue, in Havana, Venice, Warsaw.</summary>
public interface IVoiceOverGlobalConstantValue : IDataContainer
{
	string Name { get; set; }
	CtrRef<IVoiceOverConstantValue> Source { get; set; }
}
