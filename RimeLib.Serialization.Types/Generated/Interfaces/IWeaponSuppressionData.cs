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

/// <summary>WeaponSuppressionData, in Havana, Venice, Warsaw.</summary>
public interface IWeaponSuppressionData : IDataContainer
{
	float MaxDistance { get; set; }
	float MaxMultiplier { get; set; }
	float MinDistance { get; set; }
	float MinMultiplier { get; set; }
}
