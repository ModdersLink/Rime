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

/// <summary>SamplerPlugins, in Havana, Venice, Warsaw.</summary>
public interface ISamplerPlugins : IEbxSerializable
{
	ISoundGraphPluginRef Gain { get; set; }
	ISoundGraphPluginRef Pause { get; set; }
	ISoundGraphPluginRef Resample { get; set; }
	ISoundGraphPluginRef SndPlayer { get; set; }
}
