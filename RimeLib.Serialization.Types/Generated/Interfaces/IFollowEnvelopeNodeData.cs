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

/// <summary>FollowEnvelopeNodeData, in Venice, Warsaw.</summary>
public interface IFollowEnvelopeNodeData : IAudioGraphNodeData
{
	/// <summary>In Venice, Warsaw.</summary>
	float Base { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float Pivot { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float Scale { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	IAudioGraphNodePort X { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	IAudioGraphNodePort Y { get; set; }
}
