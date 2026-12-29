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
	/// InputConceptDualHoldFilter, declared in Casablanca, Glacier, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
	/// </remarks>
	public interface IInputConceptDualHoldFilter :
		IInputConceptFilter
	{
		/// <summary>
		/// The type of InputConceptDualHoldFilter.InputConcept1, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Casablanca.<br/>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Glacier, Kingston.<br/>
		/// int: 'Int32' from Incom, Walrus.<br/>
		/// </remarks>
		public union InputConcept1Union(InputConceptIdentifiers, InputConceptIdentifier, int);

		/// <summary>
		/// The type of InputConceptDualHoldFilter.InputConcept2, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Casablanca.<br/>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Glacier, Kingston.<br/>
		/// int: 'Int32' from Incom, Walrus.<br/>
		/// </remarks>
		public union InputConcept2Union(InputConceptIdentifiers, InputConceptIdentifier, int);

		/// <summary>
		/// The type of InputConceptDualHoldFilter.OutputConcept1, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Casablanca.<br/>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Glacier, Kingston.<br/>
		/// int: 'Int32' from Incom, Walrus.<br/>
		/// </remarks>
		public union OutputConcept1Union(InputConceptIdentifiers, InputConceptIdentifier, int);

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
		/// NotInputConcept1: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool NotInputConcept1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NotInputConcept2: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool NotInputConcept2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
