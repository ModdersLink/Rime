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

/// <summary>PointEnvelopeNodeData, in Havana.</summary>
public interface IPointEnvelopeNodeData : IAudioGraphNodeData
{
	/// <summary>In Havana.</summary>
	IMultiPointLine Envelope { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Region { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort X { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Y { get; set; }
}
