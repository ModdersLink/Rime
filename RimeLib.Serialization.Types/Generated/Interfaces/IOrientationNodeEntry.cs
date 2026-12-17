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

/// <summary>OrientationNodeEntry, in Havana.</summary>
public interface IOrientationNodeEntry : IAudioGraphNodePortGroup
{
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Distance { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort ListenerFovRelativeAngle { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort ListenerRelativeAngle { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort ListenerRelativePitch { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort ListenerRelativeRoll { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort ListenerRelativeYaw { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> Output { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort TowardsListenerAngle { get; set; }
}
