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

/// <summary>MusicPlayerRoutedPlugins, in Havana.</summary>
public interface IMusicPlayerRoutedPlugins : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	ISoundGraphPluginRef Gain { get; set; }
	/// <summary>In Havana.</summary>
	ISoundGraphPluginRef Pause { get; set; }
	/// <summary>In Havana.</summary>
	ISoundGraphPluginRef Rechannel { get; set; }
	/// <summary>In Havana.</summary>
	ISoundGraphPluginRef Resample { get; set; }
	/// <summary>In Havana.</summary>
	List<ISoundGraphPluginRef> Route { get; set; }
	/// <summary>In Havana.</summary>
	ISoundGraphPluginRef SndPlayer { get; set; }
}
