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
	/// RechargeablePlayerAbilityAsset, declared in Casablanca, Glacier, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Kingston, Walrus.<br/>
	/// Default of BasicPlayerAbilityAsset.RechargeTime: 1.0 in Casablanca, Glacier, Kingston, Walrus.<br/>
	/// Default of BasicPlayerAbilityAsset.RequireHoldDuringActivationTime: false in Casablanca, Glacier, Kingston, Walrus.<br/>
	/// </remarks>
	public interface IRechargeablePlayerAbilityAsset :
		IBasicPlayerAbilityAsset
	{
		/// <remarks>
		/// ChargeCount: 'Int32' in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: 1 in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// </remarks>
		int ChargeCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartChargeCount: 'Int32' in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: 0 in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// </remarks>
		int StartChargeCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RechargeablePlayerAbilityAssetAggregateReference: 'PackedEnumerationInt' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { Item: null } in Glacier, Kingston.<br/>
		/// </remarks>
		IPackedEnumerationInt RechargeablePlayerAbilityAssetAggregateReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
