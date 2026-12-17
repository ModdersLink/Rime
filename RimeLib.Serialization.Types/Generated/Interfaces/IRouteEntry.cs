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

/// <summary>RouteEntry, in Havana, Venice, Warsaw.</summary>
public interface IRouteEntry : IAudioGraphNodePortGroup
{
	IAudioGraphNodePort Amplitude { get; set; }
	IAudioGraphNodePort Output { get; set; }
	ISoundGraphPluginRef Plugin { get; set; }
}
