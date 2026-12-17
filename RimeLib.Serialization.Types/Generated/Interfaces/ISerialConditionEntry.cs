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

/// <summary>SerialConditionEntry, in Havana.</summary>
public interface ISerialConditionEntry : IAudioGraphNodePortGroup
{
	/// <summary>In Havana.</summary>
	SerialConditionOp Operation { get; set; }
	/// <summary>In Havana.</summary>
	SerialConditionSource SourceX { get; set; }
	/// <summary>In Havana.</summary>
	SerialConditionSource SourceY { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort X { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Y { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Z { get; set; }
}
