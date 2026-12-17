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

/// <summary>ANTControlTrackData, in Havana, Warsaw.</summary>
public interface IANTControlTrackData : ILinkTrackData
{
	/// <summary>In Warsaw.</summary>
	bool DisableInterpolationBetweenClips { get; set; }
	/// <summary>In Havana.</summary>
	bool ForceDisableAnimationLOD { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool HideWhenNoClip { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<IANTLayerData> LayerTracks { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<int> SkipToEndBones { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<LinearTransform> SkipToEndTransforms { get; set; }
}
