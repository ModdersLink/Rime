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

/// <summary>AILocoCoverBinding, in Havana, Venice, Warsaw.</summary>
public interface IAILocoCoverBinding : IEbxSerializable
{
	IAntRef AbsoluteDistance { get; set; }
	IAntRef AngleToNormal { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef CoverDistanceMedium { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef CoverDistanceSmall { get; set; }
	IAntRef CoverFireStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef CoverNormalVsAITrajectory { get; set; }
	IAntRef CoverTypeEnum { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef DirectionToCoverVsAITrajectory { get; set; }
	IAntRef DistanceScale { get; set; }
	IAntRef EnterCover { get; set; }
	IAntRef EnterStrategy { get; set; }
	IAntRef ExitCover { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef ExitCoverDistance { get; set; }
	IAntRef ExitStyle { get; set; }
	IAntRef IdleBehindCover { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef IdleType { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef IdleTypeChanged { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef IdleTypePrevious { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef InvalidCover { get; set; }
	/// <summary>In Venice.</summary>
	IAntRef IsCloseCover { get; set; }
	IAntRef OutAngle { get; set; }
	IAntRef PeekOut { get; set; }
	IAntRef PeekType { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef PrepareChangedToTrue { get; set; }
	IAntRef PrepareFire { get; set; }
	IAntRef StopExitCoverOutAround { get; set; }
	IAntRef ThreatAngle { get; set; }
	IAntRef ThrowGrenade { get; set; }
}
