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

/// <summary>ParameterFilterLinearNodeData, in Havana, Venice, Warsaw.</summary>
public interface IParameterFilterLinearNodeData : IAudioGraphNodeData
{
	IAudioGraphNodePort AttackSpeed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float DefaultOutputValue { get; set; }
	IAudioGraphNodePort In { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool KeepActive { get; set; }
	IAudioGraphNodePort Out { get; set; }
	IAudioGraphNodePort ReleaseSpeed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	ParameterFilterLinearNodeVersion Version { get; set; }
}
