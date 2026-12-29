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
	/// WSUIElementInputConceptIconInput_Concept, declared in Incom, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IWSUIElementInputConceptIconInput_Concept :
		IWSUIElementInputConceptIconInput
	{
		/// <summary>
		/// The type of WSUIElementInputConceptIconInput_Concept.ConceptIdentifier, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Incom, Walrus.<br/>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Whiteshark.<br/>
		/// </remarks>
		public union ConceptIdentifierUnion(int, InputConceptIdentifiers);

		/// <remarks>
		/// ActionMapsId: 'CString' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: "" in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		string ActionMapsId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConceptIdentifier: 'Int32' in Incom, Walrus, 'InputConceptIdentifiers' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: 0 in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		ConceptIdentifierUnion ConceptIdentifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
