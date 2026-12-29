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
	/// BFUIPlayerProfileStatCollection, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IBFUIPlayerProfileStatCollection :
		I_type_0xa97bf34f
	{
		/// <remarks>
		/// DimensionalStats: 'BFUIPlayerProfileDimensionalStats' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { DimensionOptions: null, Stats: null, DimensionType: 0, UseGameModeMappings: true } in Glacier.<br/>
		/// </remarks>
		IBFUIPlayerProfileDimensionalStats DimensionalStats
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsKillSwitched: 'TweakableBool' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { SettingReference: { Item: null }, FallbackValue: false } in Glacier.<br/>
		/// </remarks>
		ITweakableBool IsKillSwitched
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CounterTypeStats: 'BFUIPlayerProfileCounterTypeStats[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IBFUIPlayerProfileCounterTypeStats> CounterTypeStats
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Stats: 'BFUIPlayerProfileStat[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IBFUIPlayerProfileStat?> Stats
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StatTables: 'BFUIPlayerProfileStatTable[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IBFUIPlayerProfileStatTable?> StatTables
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LayoutType: 'BFUIPlayerProfileStatLayoutType' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		BFUIPlayerProfileStatLayoutType LayoutType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FilterMethod: 'BFUIPlayerProfileStatFilterMethod' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		BFUIPlayerProfileStatFilterMethod FilterMethod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollectionIndex: 'Int32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		int CollectionIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DestinationType: 'BFUIPlayerProfileDestinationType' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		BFUIPlayerProfileDestinationType DestinationType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
