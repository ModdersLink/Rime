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

/// <summary>SoundGraphVoiceInfo, in Havana, Venice, Warsaw.</summary>
public interface ISoundGraphVoiceInfo : IEbxSerializable
{
	List<ISoundGraphPluginInfo> Plugins { get; set; }
	/// <summary>In Venice.</summary>
	sbyte ProcessingStage { get; set; }
}
