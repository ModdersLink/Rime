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
	/// GolfEventPassEntityData, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// </remarks>
	public interface IGolfEventPassEntityData :
		IEntityData
	{
		/// <remarks>
		/// LevelToPair: 'GolfEventPassLevelData' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IGolfEventPassLevelData? LevelToPair
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CombinedRewards: 'GolfRewardDescriptionDataList' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IGolfRewardDescriptionDataList? CombinedRewards
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PurchaseEventPassOffer: 'GolfEventPassPremiumOfferData' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IGolfEventPassPremiumOfferData? PurchaseEventPassOffer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelectedClub: 'CString' in Talladega.<br/>
		/// Flags: LayoutImmutable in Talladega.<br/>
		/// Default: "" in Talladega.<br/>
		/// </remarks>
		string SelectedClub
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrentLevel: 'Int32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0 in Talladega.<br/>
		/// </remarks>
		int CurrentLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NumLevels: 'Int32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0 in Talladega.<br/>
		/// </remarks>
		int NumLevels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoEnablePresenceMessageListener: 'Boolean' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: true in Talladega.<br/>
		/// </remarks>
		bool AutoEnablePresenceMessageListener
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
