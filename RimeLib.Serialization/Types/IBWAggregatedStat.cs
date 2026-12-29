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
	/// BWAggregatedStat, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IBWAggregatedStat :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// UIData: 'BWStatsUIData' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { Name: { StringId: 0 }, Description: { StringId: 0 }, ShortDescription: { StringId: 0 }, DisplayAsPercentage: false, DisplayDecimals: false, DisplaySign: true, InvertUIDisplay: false } in Contact.<br/>
		/// </remarks>
		IBWStatsUIData UIData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugName: 'CString' in Contact.<br/>
		/// Flags: LayoutImmutable in Contact.<br/>
		/// Default: "" in Contact.<br/>
		/// </remarks>
		string DebugName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
