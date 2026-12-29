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
	/// InvestigateData, declared in Incom, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Incom, Walrus.<br/>
	/// </remarks>
	public interface IInvestigateData
	{
		/// <remarks>
		/// InvestigateCustomization: 'InvestigateSettignsCustomizations' in Incom, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Incom, Walrus.<br/>
		/// Default: { Idle: { Settings: { KnowledgeShare: { MaxShareDistance: 15.0, Enabled: false }, EndConditions: { EndOnAreaCleared: { TimeSinceAreaCleared: 1.0, Enable: false } }, MaxInvestigators: 1, MinDistIfObstruscted: 0.25, CanStandInPlaceAndLook: false, CanGetCloserIfObstructed: false }, MinTimeBeforeReinvestigatingSamePosition: 3.0, Enabled: false }, Combat: { Settings: { KnowledgeShare: { MaxShareDistance: 15.0, Enabled: false }, EndConditions: { EndOnAreaCleared: { TimeSinceAreaCleared: 1.0, Enable: false } }, MaxInvestigators: 1, MinDistIfObstruscted: 0.25, CanStandInPlaceAndLook: false, CanGetCloserIfObstructed: false }, MinTimeBeforeReinvestigatingSamePosition: 3.0, Enabled: false }, CombatSearchArea: { Settings: { KnowledgeShare: { MaxShareDistance: 15.0, Enabled: false }, EndConditions: { EndOnAreaCleared: { TimeSinceAreaCleared: 1.0, Enable: false } }, MaxInvestigators: 1, MinDistIfObstruscted: 0.25, CanStandInPlaceAndLook: false, CanGetCloserIfObstructed: false }, MinTimeBeforeReinvestigatingSamePosition: 3.0, Enabled: false }, SearchArea: { Settings: { KnowledgeShare: { MaxShareDistance: 15.0, Enabled: false }, EndConditions: { EndOnAreaCleared: { TimeSinceAreaCleared: 1.0, Enable: false } }, MaxInvestigators: 1, MinDistIfObstruscted: 0.25, CanStandInPlaceAndLook: false, CanGetCloserIfObstructed: false }, MinTimeBeforeReinvestigatingSamePosition: 3.0, Enabled: false }, MultipleInvestigatorsSettings: { MaxDistanceFromInvestigatePoint: 2.0, MaxAttempts: 4, DistTolerance: 0.25 }, Enabled: false } in Incom, Walrus.<br/>
		/// </remarks>
		IInvestigateSettignsCustomizations InvestigateCustomization
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxTimeSinceEnemyLostToStartCombatInvestigate: 'Float32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 0.0 in Incom, Walrus.<br/>
		/// </remarks>
		float MaxTimeSinceEnemyLostToStartCombatInvestigate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxTimeSinceEnemyLostToSearch: 'Float32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 10.0 in Incom, Walrus.<br/>
		/// </remarks>
		float MaxTimeSinceEnemyLostToSearch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinTimeToStayAlertWhenAlertedBySomethingOtherThanSighting: 'Float32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: -1.0 in Incom, Walrus.<br/>
		/// </remarks>
		float MinTimeToStayAlertWhenAlertedBySomethingOtherThanSighting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FallbackToSearchAreaWhenNeverSeenEnemyTime: 'Float32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 0.0 in Incom, Walrus.<br/>
		/// </remarks>
		float FallbackToSearchAreaWhenNeverSeenEnemyTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinTimeFromRecentThreatToSearchArea: 'Float32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 0.0 in Incom, Walrus.<br/>
		/// </remarks>
		float MinTimeFromRecentThreatToSearchArea
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CombatInvestigateCanExceedMaxSearchTime: 'Boolean' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: true in Incom, Walrus.<br/>
		/// </remarks>
		bool CombatInvestigateCanExceedMaxSearchTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AreaSearchWithoutCombatInvestigate: 'Boolean' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: false in Incom, Walrus.<br/>
		/// </remarks>
		bool AreaSearchWithoutCombatInvestigate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InvestigateLatestSound: 'Boolean' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: true in Incom, Walrus.<br/>
		/// </remarks>
		bool InvestigateLatestSound
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseInvestigationPriorities: 'Boolean' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: false in Incom, Walrus.<br/>
		/// </remarks>
		bool UseInvestigationPriorities
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
