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

/// <summary>DynamicFireCellFXAsset, in Warsaw.</summary>
public interface IDynamicFireCellFXAsset : IDataContainerPolicyAsset
{
	/// <summary>In Warsaw.</summary>
	RefArray<ICellFX> CellFXList { get; set; }
	/// <summary>In Warsaw.</summary>
	IQualityScalableFloat MinSmokeSeparationDistance { get; set; }
	/// <summary>In Warsaw.</summary>
	RefArray<IEffectBlueprint> SmokeEffect { get; set; }
}
