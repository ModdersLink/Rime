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

/// <summary>ScaleTransformLayerData, in Havana, Warsaw.</summary>
public interface IScaleTransformLayerData : ITransformLayerData
{
	/// <summary>In Havana.</summary>
	bool IsUniform { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IFloatTrackData> ScaleX { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IFloatTrackData> ScaleY { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IFloatTrackData> ScaleZ { get; set; }
}
