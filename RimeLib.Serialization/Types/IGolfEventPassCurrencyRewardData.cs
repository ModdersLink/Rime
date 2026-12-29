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
	/// GolfEventPassCurrencyRewardData, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// </remarks>
	public interface IGolfEventPassCurrencyRewardData :
		IDataContainer
	{
		/// <remarks>
		/// CurrencyRewards: 'GolfCurrencyDataList' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// Default: { Currencies: null } in Talladega.<br/>
		/// </remarks>
		IGolfCurrencyDataList CurrencyRewards
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tier: 'GolfEventPassRewardTier' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0 in Talladega.<br/>
		/// </remarks>
		GolfEventPassRewardTier Tier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
