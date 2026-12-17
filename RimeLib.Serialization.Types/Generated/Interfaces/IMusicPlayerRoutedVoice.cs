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

/// <summary>MusicPlayerRoutedVoice, in Havana.</summary>
public interface IMusicPlayerRoutedVoice : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	byte LayerCount { get; set; }
	/// <summary>In Havana.</summary>
	List<IMusicPlayerRoutedPlugins> RoutedPlugins { get; set; }
	/// <summary>In Havana.</summary>
	List<IMusicPlayerRoutedTargetPlugins> RoutedTargetPlugins { get; set; }
}
