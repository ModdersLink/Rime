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

/// <summary>TargetCameraSpectatorViewComponentData, in Havana, Warsaw.</summary>
public interface ITargetCameraSpectatorViewComponentData : ISpectatorViewComponentData
{
	/// <summary>In Havana, Warsaw.</summary>
	bool AllowFirstPersonDeath { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IChaseCameraData> ThirdPersonCamera { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IChaseCameraData> ThirdPersonCharacterCamera { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IChaseCameraData> ThirdPersonJetCamera { get; set; }
}
