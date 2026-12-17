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

/// <summary>PhysicsNodeData, in Havana, Venice, Warsaw.</summary>
public interface IPhysicsNodeData : IAudioGraphNodeData
{
	IAudioGraphNodePort Azimuth { get; set; }
	IAudioGraphNodePort Distance { get; set; }
	IAudioGraphNodePort ElevationAngle { get; set; }
	RefArray<IPhysicsEntry> Entries { get; set; }
	IAudioGraphNodePort RelativeVelocity { get; set; }
	IAudioGraphNodePort Velocity { get; set; }
}
