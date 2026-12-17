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

/// <summary>Crossfader2NodeData, in Havana, Venice, Warsaw.</summary>
public interface ICrossfader2NodeData : IAudioGraphNodeData
{
	IAudioGraphNodePort Ctrl { get; set; }
	IAudioGraphNodePort CtrlOut1 { get; set; }
	IAudioGraphNodePort CtrlOut2 { get; set; }
}
