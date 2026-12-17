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

/// <summary>ParameterFilterLpNodeData, in Havana, Venice, Warsaw.</summary>
public interface IParameterFilterLpNodeData : IAudioGraphNodeData
{
	IAudioGraphNodePort Hz { get; set; }
	IAudioGraphNodePort In { get; set; }
	IAudioGraphNodePort Out { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	ParameterFilterLpNodeVersion Version { get; set; }
}
