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

/// <summary>SoundGraphInfo, in Havana, Venice, Warsaw.</summary>
public interface ISoundGraphInfo : IEbxSerializable
{
	List<ISoundGraphPluginConnection> Connections { get; set; }
	List<ISoundGraphPluginConstructParam> ConstructParams { get; set; }
	List<ISoundGraphLinkedPluginAttribute> LinkedPluginAttributes { get; set; }
	uint PluginCount { get; set; }
	uint PluginsParamCount { get; set; }
	List<ISoundGraphVoiceInfo> Voices { get; set; }
}
