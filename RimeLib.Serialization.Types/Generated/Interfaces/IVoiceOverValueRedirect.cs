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

/// <summary>VoiceOverValueRedirect, in Havana, Venice, Warsaw.</summary>
public interface IVoiceOverValueRedirect : IDataContainer
{
	CtrRef<IVoiceOverValue> Source { get; set; }
	CtrRef<IVoiceOverValue> Target { get; set; }
}
