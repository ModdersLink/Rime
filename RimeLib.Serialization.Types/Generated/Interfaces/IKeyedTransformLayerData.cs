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

/// <summary>KeyedTransformLayerData, in Havana, Warsaw.</summary>
public interface IKeyedTransformLayerData : ITransformLayerData
{
	/// <summary>In Havana.</summary>
	bool ForceMinimumRotationPathBetweenKeys { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IFloatTrackData> RotationX { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IFloatTrackData> RotationY { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IFloatTrackData> RotationZ { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IFloatTrackData> TranslationX { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IFloatTrackData> TranslationY { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IFloatTrackData> TranslationZ { get; set; }
}
