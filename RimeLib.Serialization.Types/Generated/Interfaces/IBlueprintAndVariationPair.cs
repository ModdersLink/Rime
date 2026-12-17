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

/// <summary>BlueprintAndVariationPair, in Venice.</summary>
public interface IBlueprintAndVariationPair : IAsset
{
	/// <summary>In Venice.</summary>
	CtrRef<IAsset> BaseAsset { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IObjectVariation> Variation { get; set; }
}
