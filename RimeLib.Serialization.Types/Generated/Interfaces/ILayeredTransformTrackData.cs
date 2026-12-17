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

/// <summary>LayeredTransformTrackData, in Havana, Warsaw.</summary>
public interface ILayeredTransformTrackData : IPropertyTrackBaseData
{
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<ITransformLayerData> LayerTracks { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int TimelineOriginPinId { get; set; }
}
