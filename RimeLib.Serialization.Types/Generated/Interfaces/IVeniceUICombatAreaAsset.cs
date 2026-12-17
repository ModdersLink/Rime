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

/// <summary>VeniceUICombatAreaAsset, in Venice, Warsaw.</summary>
public interface IVeniceUICombatAreaAsset : IUICombatAreaAsset
{
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<IUIDistanceFieldAsset> DistanceField { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<IUIDistanceFieldAsset> SurroundingDistanceField { get; set; }
}
