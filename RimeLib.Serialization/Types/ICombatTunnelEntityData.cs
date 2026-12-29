///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// CombatTunnelEntityData, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface ICombatTunnelEntityData :
		IEntityData
	{
		/// <remarks>
		/// DamageAreaType: 'StarshipHealthComponentDamageAreaType' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 4 in Incom.<br/>
		/// </remarks>
		StarshipHealthComponentDamageAreaType DamageAreaType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageRatioOverDistanceRatioCurve: 'FloatCurve' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IFloatCurve? DamageRatioOverDistanceRatioCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
