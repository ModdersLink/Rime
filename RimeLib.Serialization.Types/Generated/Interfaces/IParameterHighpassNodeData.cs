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

/// <summary>ParameterHighpassNodeData, in Havana.</summary>
public interface IParameterHighpassNodeData : IAudioGraphNodeData
{
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Frequency { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort In { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Out { get; set; }
}
