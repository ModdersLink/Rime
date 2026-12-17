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

/// <summary>VoiceOverNodeConfigData, in Havana, Warsaw.</summary>
public interface IVoiceOverNodeConfigData : IDataContainer
{
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IVoiceOverNode> Node { get; set; }
}
