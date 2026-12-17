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

/// <summary>OrientationNodeData, in Havana, Venice, Warsaw.</summary>
public interface IOrientationNodeData : IAudioGraphNodeData
{
	/// <summary>In Havana.</summary>
	RefArray<IDataContainer> Entries { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAudioGraphNodePort ListenerAngularVelocity { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	IAudioGraphNodePort ListenerRelativePitch { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	IAudioGraphNodePort ListenerRelativeRoll { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	IAudioGraphNodePort ListenerRelativeYaw { get; set; }
	/// <summary>In Warsaw.</summary>
	IAudioGraphNodePort TowardsListenerAngle { get; set; }
}
