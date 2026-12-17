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

/// <summary>VoiceOverEventNodeConfigData, in Havana, Warsaw.</summary>
public interface IVoiceOverEventNodeConfigData : IVoiceOverNodeConfigData
{
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IVoiceOverEvent> Event { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<IVoiceOverValueRedirect> Redirects { get; set; }
}
