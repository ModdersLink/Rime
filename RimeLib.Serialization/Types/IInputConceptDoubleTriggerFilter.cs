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
	/// InputConceptDoubleTriggerFilter, declared in Casablanca, Glacier, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
	/// </remarks>
	public interface IInputConceptDoubleTriggerFilter :
		IInputConceptFilter
	{
		/// <summary>
		/// The type of InputConceptDoubleTriggerFilter.InputConcept, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Casablanca.<br/>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Glacier, Kingston.<br/>
		/// int: 'Int32' from Incom, Walrus.<br/>
		/// </remarks>
		public union InputConceptUnion(InputConceptIdentifiers, InputConceptIdentifier, int);

		/// <summary>
		/// The type of InputConceptDoubleTriggerFilter.DoubleTriggerConcept, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Casablanca.<br/>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Glacier, Kingston.<br/>
		/// int: 'Int32' from Incom, Walrus.<br/>
		/// </remarks>
		public union DoubleTriggerConceptUnion(InputConceptIdentifiers, InputConceptIdentifier, int);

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
		/// DoubleTriggerConcept: 'InputConceptIdentifiers' in Casablanca, 'InputConceptIdentifier' in Glacier, Kingston, 'Int32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: 347 in Casablanca, 2009811455 in Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		DoubleTriggerConceptUnion DoubleTriggerConcept
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SingleTriggerConcept: 'Int32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 2009811455 in Incom.<br/>
		/// </remarks>
		int SingleTriggerConcept
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
