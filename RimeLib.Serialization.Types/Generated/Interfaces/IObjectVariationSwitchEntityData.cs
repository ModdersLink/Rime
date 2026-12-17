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

/// <summary>ObjectVariationSwitchEntityData, in Havana, Venice, Warsaw.</summary>
public interface IObjectVariationSwitchEntityData : IEntityData
{
	CtrRef<IObjectVariation> Variation1 { get; set; }
	CtrRef<IObjectVariation> Variation2 { get; set; }
}
