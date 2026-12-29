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
	/// AwardDataTree, declared in Casablanca, Contact, DAI, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, DAI, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IAwardDataTree :
		IAwardableTreeBase,
		ITreeBase
	{
		/// <summary>
		/// The type of AwardDataTree.FilteredAwards, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IAwardData?&gt;: 'AwardData[]' from Contact, DAI, Havana, Incom, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// IList&lt;IDataContainer?&gt;: 'DataContainer[]' from MOHW.<br/>
		/// </remarks>
		public union FilteredAwardsUnion(IList<IAwardData?>, IList<IDataContainer?>);

		/// <remarks>
		/// FilteredAwards: 'AwardData[]' in Contact, DAI, Havana, Incom, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark, 'DataContainer[]' in MOHW.<br/>
		/// Flags: none in Contact, DAI, Havana, Incom, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		FilteredAwardsUnion FilteredAwards
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FilteredHonors: 'AwardHonorData[]' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: none in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		IList<IAwardHonorData?> FilteredHonors
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CategorizedAwards: 'CategorizedAwardData' in PVZGW1, PVZGW2.<br/>
		/// Flags: none in PVZGW1, PVZGW2.<br/>
		/// Default: { Awards: null, Category: null, Children: null, ActivationOrder: 0 } in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		ICategorizedAwardData CategorizedAwards
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Persistent: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: true in PVZGW3.<br/>
		/// </remarks>
		bool Persistent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SyncedAwards: 'AwardData[]' in Tunguska.<br/>
		/// Flags: none in Tunguska.<br/>
		/// </remarks>
		IList<IAwardData?> SyncedAwards
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MissionFilters: 'MissionFilter[]' in Tunguska.<br/>
		/// Flags: none in Tunguska.<br/>
		/// </remarks>
		IList<IMissionFilter?> MissionFilters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MedalSettings: 'MedalData' in Tunguska.<br/>
		/// Flags: Blittable in Tunguska.<br/>
		/// Default: { ResetIntervalDays: 7, ResetIntervalHours: 0, ResetIntervalMinutes: 0, ResetIntervalSeconds: 0, SelectableMedalsCount: 5 } in Tunguska.<br/>
		/// </remarks>
		IMedalData MedalSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
