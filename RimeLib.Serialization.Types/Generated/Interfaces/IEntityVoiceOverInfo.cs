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

/// <summary>EntityVoiceOverInfo, in Havana, Venice, Warsaw.</summary>
public interface IEntityVoiceOverInfo : IDataContainer
{
	RefArray<IVoiceOverLabel> Labels { get; set; }
	CtrRef<IVoiceOverObject> VoiceOverType { get; set; }
}
