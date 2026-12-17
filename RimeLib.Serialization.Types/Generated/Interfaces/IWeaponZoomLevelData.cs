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

/// <summary>WeaponZoomLevelData, in Havana, Warsaw.</summary>
public interface IWeaponZoomLevelData : IDataContainer
{
	/// <summary>In Havana, Warsaw.</summary>
	IWeaponAnimationSettingsData AnimationSettings { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float RenderFov { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IFOVTransitionData> RenderFovTransition { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	SightType SightType { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ZoomDisabledTransitionTimer { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<float> ZoomInOutMeshTransitionFactors { get; set; }
}
