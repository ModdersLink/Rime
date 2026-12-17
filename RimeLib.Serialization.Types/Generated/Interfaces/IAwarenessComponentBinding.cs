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

/// <summary>AwarenessComponentBinding, in Havana, Warsaw.</summary>
public interface IAwarenessComponentBinding : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef AmbientThreat { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef ExplosionDirection { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef ExplosionNearby { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef HasAwarenessTarget { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef NearbyThreat { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef NearbyThreatDirection { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef RelativeLookAtPitch { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef RelativeLookAtYaw { get; set; }
}
