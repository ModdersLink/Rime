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

/// <summary>ParameterCrossfadeNodeData, in Havana.</summary>
public interface IParameterCrossfadeNodeData : IAudioGraphNodeData
{
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Control { get; set; }
	/// <summary>In Havana.</summary>
	CrossfadeType CrossfadeType { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Input0 { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Input1 { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Out { get; set; }
}
