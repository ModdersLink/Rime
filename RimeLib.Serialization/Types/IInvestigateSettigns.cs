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
	/// InvestigateSettigns, declared in Incom, Tunguska, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Incom, Walrus, Blittable | ValueType in Tunguska.<br/>
	/// </remarks>
	public interface IInvestigateSettigns
	{
		/// <remarks>
		/// KnowledgeShare: 'InvestigateSettignsKnowledgeSharing' in Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Incom, Walrus, Blittable in Tunguska.<br/>
		/// Default: { MaxShareDistance: 15.0, Enabled: false } in Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		IInvestigateSettignsKnowledgeSharing KnowledgeShare
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EndConditions: 'InvestigateEndConditions' in Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Incom, Walrus, Blittable in Tunguska.<br/>
		/// Default: { EndOnAreaCleared: { TimeSinceAreaCleared: 1.0, Enable: false } } in Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		IInvestigateEndConditions EndConditions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxInvestigators: 'Int32' in Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Tunguska, Walrus.<br/>
		/// Default: 1 in Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		int MaxInvestigators
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinDistIfObstruscted: 'Float32' in Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Tunguska, Walrus.<br/>
		/// Default: 0.25 in Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		float MinDistIfObstruscted
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CanStandInPlaceAndLook: 'Boolean' in Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Tunguska, Walrus.<br/>
		/// Default: false in Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		bool CanStandInPlaceAndLook
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CanGetCloserIfObstructed: 'Boolean' in Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Tunguska, Walrus.<br/>
		/// Default: false in Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		bool CanGetCloserIfObstructed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
