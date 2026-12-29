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
	/// InvestigateSettignsCustomizations, declared in Incom, Tunguska, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Incom, Walrus, Blittable | ValueType in Tunguska.<br/>
	/// </remarks>
	public interface IInvestigateSettignsCustomizations
	{
		/// <remarks>
		/// Idle: 'InvestigateSettignsCustomization' in Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Incom, Walrus, Blittable in Tunguska.<br/>
		/// Default: { Settings: { KnowledgeShare: { MaxShareDistance: 15.0, Enabled: false }, EndConditions: { EndOnAreaCleared: { TimeSinceAreaCleared: 1.0, Enable: false } }, MaxInvestigators: 1, MinDistIfObstruscted: 0.25, CanStandInPlaceAndLook: false, CanGetCloserIfObstructed: false }, MinTimeBeforeReinvestigatingSamePosition: 3.0, Enabled: false } in Incom, Walrus, { MinTimeBeforeReinvestigatingSamePosition: 3.0, Settings: { MaxInvestigators: 1, MinDistIfObstruscted: 0.25, KnowledgeShare: { MaxShareDistance: 15.0, Enabled: false }, EndConditions: { EndOnAreaCleared: { TimeSinceAreaCleared: 1.0, Enable: false } }, CanStandInPlaceAndLook: false, CanGetCloserIfObstructed: false }, Enabled: false } in Tunguska.<br/>
		/// </remarks>
		IInvestigateSettignsCustomization Idle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Combat: 'InvestigateSettignsCustomization' in Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Incom, Walrus, Blittable in Tunguska.<br/>
		/// Default: { Settings: { KnowledgeShare: { MaxShareDistance: 15.0, Enabled: false }, EndConditions: { EndOnAreaCleared: { TimeSinceAreaCleared: 1.0, Enable: false } }, MaxInvestigators: 1, MinDistIfObstruscted: 0.25, CanStandInPlaceAndLook: false, CanGetCloserIfObstructed: false }, MinTimeBeforeReinvestigatingSamePosition: 3.0, Enabled: false } in Incom, Walrus, { MinTimeBeforeReinvestigatingSamePosition: 3.0, Settings: { MaxInvestigators: 1, MinDistIfObstruscted: 0.25, KnowledgeShare: { MaxShareDistance: 15.0, Enabled: false }, EndConditions: { EndOnAreaCleared: { TimeSinceAreaCleared: 1.0, Enable: false } }, CanStandInPlaceAndLook: false, CanGetCloserIfObstructed: false }, Enabled: false } in Tunguska.<br/>
		/// </remarks>
		IInvestigateSettignsCustomization Combat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CombatSearchArea: 'InvestigateSettignsCustomization' in Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Incom, Walrus, Blittable in Tunguska.<br/>
		/// Default: { Settings: { KnowledgeShare: { MaxShareDistance: 15.0, Enabled: false }, EndConditions: { EndOnAreaCleared: { TimeSinceAreaCleared: 1.0, Enable: false } }, MaxInvestigators: 1, MinDistIfObstruscted: 0.25, CanStandInPlaceAndLook: false, CanGetCloserIfObstructed: false }, MinTimeBeforeReinvestigatingSamePosition: 3.0, Enabled: false } in Incom, Walrus, { MinTimeBeforeReinvestigatingSamePosition: 3.0, Settings: { MaxInvestigators: 1, MinDistIfObstruscted: 0.25, KnowledgeShare: { MaxShareDistance: 15.0, Enabled: false }, EndConditions: { EndOnAreaCleared: { TimeSinceAreaCleared: 1.0, Enable: false } }, CanStandInPlaceAndLook: false, CanGetCloserIfObstructed: false }, Enabled: false } in Tunguska.<br/>
		/// </remarks>
		IInvestigateSettignsCustomization CombatSearchArea
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SearchArea: 'InvestigateSettignsCustomization' in Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Incom, Walrus, Blittable in Tunguska.<br/>
		/// Default: { Settings: { KnowledgeShare: { MaxShareDistance: 15.0, Enabled: false }, EndConditions: { EndOnAreaCleared: { TimeSinceAreaCleared: 1.0, Enable: false } }, MaxInvestigators: 1, MinDistIfObstruscted: 0.25, CanStandInPlaceAndLook: false, CanGetCloserIfObstructed: false }, MinTimeBeforeReinvestigatingSamePosition: 3.0, Enabled: false } in Incom, Walrus, { MinTimeBeforeReinvestigatingSamePosition: 3.0, Settings: { MaxInvestigators: 1, MinDistIfObstruscted: 0.25, KnowledgeShare: { MaxShareDistance: 15.0, Enabled: false }, EndConditions: { EndOnAreaCleared: { TimeSinceAreaCleared: 1.0, Enable: false } }, CanStandInPlaceAndLook: false, CanGetCloserIfObstructed: false }, Enabled: false } in Tunguska.<br/>
		/// </remarks>
		IInvestigateSettignsCustomization SearchArea
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MultipleInvestigatorsSettings: 'InvestigateSettingsMultipleInvestigators' in Incom, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Incom, Walrus.<br/>
		/// Default: { MaxDistanceFromInvestigatePoint: 2.0, MaxAttempts: 4, DistTolerance: 0.25 } in Incom, Walrus.<br/>
		/// </remarks>
		IInvestigateSettingsMultipleInvestigators MultipleInvestigatorsSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Tunguska, Walrus.<br/>
		/// Default: false in Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
