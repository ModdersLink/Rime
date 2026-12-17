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

/// <summary>TransformLayerData, in Havana, Warsaw.</summary>
public interface ITransformLayerData : ITimelineTrackData
{
	/// <summary>In Havana, Warsaw.</summary>
	LayeredTransform_BlendType Blendtype { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IFloatTrackData> Weight { get; set; }
}
