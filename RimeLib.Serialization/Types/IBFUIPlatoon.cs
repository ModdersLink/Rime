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
	/// BFUIPlatoon, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier.<br/>
	/// </remarks>
	public interface IBFUIPlatoon
	{
		/// <remarks>
		/// Stats: 'BFUIPlatoonStats' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { GlobalMedianKD: { Name: null, Icon: null, WeightedFloatValue: 0.0, LocalFloatValue: 0.0, StatValue: 0, StatDeltaValue: 0, StatIdentifier: 0, SourceType: 0, DisplayType: 0, WeightedValue: 0, DestinationType: 0, FloatValue: 0.0, CounterType: 0, LocalStatValue: 0, FloatDeltaValue: 0.0, IsEmpty: true, IsFloatValue: false, _field_0x730a95b3: false, _field_0x151697c5: false }, CurrentSeasonMedianKD: { Name: null, Icon: null, WeightedFloatValue: 0.0, LocalFloatValue: 0.0, StatValue: 0, StatDeltaValue: 0, StatIdentifier: 0, SourceType: 0, DisplayType: 0, WeightedValue: 0, DestinationType: 0, FloatValue: 0.0, CounterType: 0, LocalStatValue: 0, FloatDeltaValue: 0.0, IsEmpty: true, IsFloatValue: false, _field_0x730a95b3: false, _field_0x151697c5: false }, GlobalStats: null, CurrentSeasonStats: null } in Glacier.<br/>
		/// </remarks>
		IBFUIPlatoonStats Stats
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Creator: 'BFUIPlatoonMember' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { RankNumber: 0, NucleusId: 0, PersonaId: 0, MemberSince: null, PlatformIcon: null, MemberSinceRaw: 0, Name: null, Role: 0, IsFriend: false, IsOnline: false } in Glacier.<br/>
		/// </remarks>
		IBFUIPlatoonMember Creator
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SummaryData: 'BFUIPlatoonSummary' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { CreationDateRaw: 0, Id: "", Tag: null, creationDate: null, Name: null, Description: null, AccessType: 0, MemberCount: 0 } in Glacier.<br/>
		/// </remarks>
		IBFUIPlatoonSummary SummaryData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RawTag: 'CString' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: "" in Glacier.<br/>
		/// </remarks>
		string RawTag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Members: 'BFUIPlatoonMember[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IBFUIPlatoonMember> Members
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RawDescription: 'CString' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: "" in Glacier.<br/>
		/// </remarks>
		string RawDescription
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RawName: 'CString' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: "" in Glacier.<br/>
		/// </remarks>
		string RawName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FriendCount: 'Int32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		int FriendCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
