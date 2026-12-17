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

/// <summary>MultiTapParamDelayEntry, in Havana.</summary>
public interface IMultiTapParamDelayEntry : IAudioGraphNodePortGroup
{
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort DelayIndex { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Tap { get; set; }
}
