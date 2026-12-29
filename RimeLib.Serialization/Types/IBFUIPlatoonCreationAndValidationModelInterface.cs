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
	/// BFUIPlatoonCreationAndValidationModelInterface, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IBFUIPlatoonCreationAndValidationModelInterface :
		IStrictModelInterface
	{
		/// <remarks>
		/// creationValidationData: 'BFUIPlatoonCreationValidationData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { PlatoonData: { Stats: { GlobalMedianKD: { Name: null, Icon: null, WeightedFloatValue: 0.0, LocalFloatValue: 0.0, StatValue: 0, StatDeltaValue: 0, StatIdentifier: 0, SourceType: 0, DisplayType: 0, WeightedValue: 0, DestinationType: 0, FloatValue: 0.0, CounterType: 0, LocalStatValue: 0, FloatDeltaValue: 0.0, IsEmpty: true, IsFloatValue: false, _field_0x730a95b3: false, _field_0x151697c5: false }, CurrentSeasonMedianKD: { Name: null, Icon: null, WeightedFloatValue: 0.0, LocalFloatValue: 0.0, StatValue: 0, StatDeltaValue: 0, StatIdentifier: 0, SourceType: 0, DisplayType: 0, WeightedValue: 0, DestinationType: 0, FloatValue: 0.0, CounterType: 0, LocalStatValue: 0, FloatDeltaValue: 0.0, IsEmpty: true, IsFloatValue: false, _field_0x730a95b3: false, _field_0x151697c5: false }, GlobalStats: null, CurrentSeasonStats: null }, Creator: { RankNumber: 0, NucleusId: 0, PersonaId: 0, MemberSince: null, PlatformIcon: null, MemberSinceRaw: 0, Name: null, Role: 0, IsFriend: false, IsOnline: false }, SummaryData: { CreationDateRaw: 0, Id: "", Tag: null, creationDate: null, Name: null, Description: null, AccessType: 0, MemberCount: 0 }, RawTag: "", Members: null, RawDescription: "", RawName: "", FriendCount: 0 }, ErrorCodes: null, LoadingState: 0 } in Glacier.<br/>
		/// </remarks>
		IBFUIPlatoonCreationValidationData creationValidationData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
