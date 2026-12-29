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
	/// InputConceptComboFilter, declared in Casablanca, Glacier, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
	/// </remarks>
	public interface IInputConceptComboFilter :
		IInputConceptFilter
	{
		/// <summary>
		/// The type of InputConceptComboFilter.InputConcept1, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Casablanca.<br/>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Glacier, Kingston.<br/>
		/// int: 'Int32' from Incom, Walrus.<br/>
		/// </remarks>
		public union InputConcept1Union(InputConceptIdentifiers, InputConceptIdentifier, int);

		/// <summary>
		/// The type of InputConceptComboFilter.InputConcept2, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Casablanca.<br/>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Glacier, Kingston.<br/>
		/// int: 'Int32' from Incom, Walrus.<br/>
		/// </remarks>
		public union InputConcept2Union(InputConceptIdentifiers, InputConceptIdentifier, int);

		/// <summary>
		/// The type of InputConceptComboFilter.OutputConcept1, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Casablanca.<br/>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Glacier, Kingston.<br/>
		/// int: 'Int32' from Incom, Walrus.<br/>
		/// </remarks>
		public union OutputConcept1Union(InputConceptIdentifiers, InputConceptIdentifier, int);

		/// <summary>
		/// The type of InputConceptComboFilter.OutputConcept2, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Casablanca.<br/>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Glacier, Kingston.<br/>
		/// int: 'Int32' from Incom, Walrus.<br/>
		/// </remarks>
		public union OutputConcept2Union(InputConceptIdentifiers, InputConceptIdentifier, int);

		/// <summary>
		/// The type of InputConceptComboFilter.OutputComboConcept, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Casablanca.<br/>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Glacier, Kingston.<br/>
		/// int: 'Int32' from Incom, Walrus.<br/>
		/// </remarks>
		public union OutputComboConceptUnion(InputConceptIdentifiers, InputConceptIdentifier, int);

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
		/// InputConcept1: 'InputConceptIdentifiers' in Casablanca, 'InputConceptIdentifier' in Glacier, Kingston, 'Int32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: 347 in Casablanca, 2009811455 in Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		InputConcept1Union InputConcept1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputConcept2: 'InputConceptIdentifiers' in Casablanca, 'InputConceptIdentifier' in Glacier, Kingston, 'Int32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: 347 in Casablanca, 2009811455 in Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		InputConcept2Union InputConcept2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutputConcept1: 'InputConceptIdentifiers' in Casablanca, 'InputConceptIdentifier' in Glacier, Kingston, 'Int32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: 347 in Casablanca, 2009811455 in Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		OutputConcept1Union OutputConcept1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutputConcept2: 'InputConceptIdentifiers' in Casablanca, 'InputConceptIdentifier' in Glacier, Kingston, 'Int32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: 347 in Casablanca, 2009811455 in Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		OutputConcept2Union OutputConcept2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutputComboConcept: 'InputConceptIdentifiers' in Casablanca, 'InputConceptIdentifier' in Glacier, Kingston, 'Int32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: 347 in Casablanca, 2009811455 in Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		OutputComboConceptUnion OutputComboConcept
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
