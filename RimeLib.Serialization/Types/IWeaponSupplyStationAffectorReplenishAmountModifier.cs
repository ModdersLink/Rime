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
	/// WeaponSupplyStationAffectorReplenishAmountModifier, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IWeaponSupplyStationAffectorReplenishAmountModifier :
		IWeaponModifierDynamicBase
	{
		/// <remarks>
		/// AmmoReplenishAmount: 'Int32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		int AmmoReplenishAmount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponSupplyStationAffectorReplenishAmountModifierAggregateReference: 'PackedEnumerationInt' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Item: null } in Glacier.<br/>
		/// </remarks>
		IPackedEnumerationInt WeaponSupplyStationAffectorReplenishAmountModifierAggregateReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
