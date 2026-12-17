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

/// <summary>MeshAndVariationPair, in Havana, Warsaw.</summary>
public interface IMeshAndVariationPair : IObjectBlueprint
{
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IMeshAsset> MeshAsset { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IObjectVariation> Variation { get; set; }
}
