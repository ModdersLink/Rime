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

/// <summary>MusicPlayerPlugins, in Havana, Warsaw.</summary>
public interface IMusicPlayerPlugins : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	ISoundGraphPluginRef Gain { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	ISoundGraphPluginRef Pause { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	ISoundGraphPluginRef Rechannel { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	ISoundGraphPluginRef Resample { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	ISoundGraphPluginRef SndPlayer { get; set; }
}
