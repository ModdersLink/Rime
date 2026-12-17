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

/// <summary>JoypadNodeData, in Venice.</summary>
public interface IJoypadNodeData : IAudioGraphNodeData
{
	/// <summary>In Venice.</summary>
	IAudioGraphNodePort AButton { get; set; }
	/// <summary>In Venice.</summary>
	IAudioGraphNodePort BButton { get; set; }
	/// <summary>In Venice.</summary>
	IAudioGraphNodePort LeftAnalogX { get; set; }
	/// <summary>In Venice.</summary>
	IAudioGraphNodePort LeftAnalogY { get; set; }
	/// <summary>In Venice.</summary>
	IAudioGraphNodePort RightAnalogX { get; set; }
	/// <summary>In Venice.</summary>
	IAudioGraphNodePort RightAnalogY { get; set; }
}
