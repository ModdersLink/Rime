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
	/// InputConceptSplitFilter, declared in Casablanca, Glacier, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
	/// </remarks>
	public interface IInputConceptSplitFilter :
		IInputConceptFilter
	{
		/// <summary>
		/// The type of InputConceptSplitFilter.InputConcept, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Casablanca.<br/>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Glacier, Kingston.<br/>
		/// int: 'Int32' from Incom, Walrus.<br/>
		/// </remarks>
		public union InputConceptUnion(InputConceptIdentifiers, InputConceptIdentifier, int);

		/// <summary>
		/// The type of InputConceptSplitFilter.QuickConcept, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Casablanca.<br/>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Glacier, Kingston.<br/>
		/// int: 'Int32' from Incom, Walrus.<br/>
		/// </remarks>
		public union QuickConceptUnion(InputConceptIdentifiers, InputConceptIdentifier, int);

		/// <summary>
		/// The type of InputConceptSplitFilter.DoubleConcept, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Casablanca.<br/>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Glacier, Kingston.<br/>
		/// </remarks>
		public union DoubleConceptUnion(InputConceptIdentifiers, InputConceptIdentifier);

		/// <summary>
		/// The type of InputConceptSplitFilter.HoldConcept, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Casablanca.<br/>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Glacier, Kingston.<br/>
		/// int: 'Int32' from Incom, Walrus.<br/>
		/// </remarks>
		public union HoldConceptUnion(InputConceptIdentifiers, InputConceptIdentifier, int);

		/// <remarks>
		/// TimeLimit: 'Float32' in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: 0.1 in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		float TimeLimit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputConcept: 'InputConceptIdentifiers' in Casablanca, 'InputConceptIdentifier' in Glacier, Kingston, 'Int32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: 347 in Casablanca, 2009811455 in Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		InputConceptUnion InputConcept
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// QuickConcept: 'InputConceptIdentifiers' in Casablanca, 'InputConceptIdentifier' in Glacier, Kingston, 'Int32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: 347 in Casablanca, 2009811455 in Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		QuickConceptUnion QuickConcept
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DoubleConcept: 'InputConceptIdentifiers' in Casablanca, 'InputConceptIdentifier' in Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: 347 in Casablanca, 2009811455 in Glacier, Kingston.<br/>
		/// </remarks>
		DoubleConceptUnion DoubleConcept
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HoldConcept: 'InputConceptIdentifiers' in Casablanca, 'InputConceptIdentifier' in Glacier, Kingston, 'Int32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: 347 in Casablanca, 2009811455 in Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		HoldConceptUnion HoldConcept
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HoldTimeOverride: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: -1.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float HoldTimeOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xb995ca76: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool _field_0xb995ca76
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
