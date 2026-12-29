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
	/// InvestigateSettignsCustomization, declared in Incom, Tunguska, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Incom, Walrus, Blittable | ValueType in Tunguska.<br/>
	/// </remarks>
	public interface IInvestigateSettignsCustomization
	{
		/// <remarks>
		/// Settings: 'InvestigateSettigns' in Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Incom, Walrus, Blittable in Tunguska.<br/>
		/// Default: { KnowledgeShare: { MaxShareDistance: 15.0, Enabled: false }, EndConditions: { EndOnAreaCleared: { TimeSinceAreaCleared: 1.0, Enable: false } }, MaxInvestigators: 1, MinDistIfObstruscted: 0.25, CanStandInPlaceAndLook: false, CanGetCloserIfObstructed: false } in Incom, Walrus, { MaxInvestigators: 1, MinDistIfObstruscted: 0.25, KnowledgeShare: { MaxShareDistance: 15.0, Enabled: false }, EndConditions: { EndOnAreaCleared: { TimeSinceAreaCleared: 1.0, Enable: false } }, CanStandInPlaceAndLook: false, CanGetCloserIfObstructed: false } in Tunguska.<br/>
		/// </remarks>
		IInvestigateSettigns Settings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinTimeBeforeReinvestigatingSamePosition: 'Float32' in Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Tunguska, Walrus.<br/>
		/// Default: 3.0 in Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		float MinTimeBeforeReinvestigatingSamePosition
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
