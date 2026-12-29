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
	/// PlayerConceptInputTriggerEntityData, declared in Glacier, Incom, Kingston, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Incom, Kingston, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IPlayerConceptInputTriggerEntityData :
		IEntityData
	{
		/// <summary>
		/// The type of PlayerConceptInputTriggerEntityData.Concept, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Glacier, Kingston.<br/>
		/// int: 'Int32' from Incom, Walrus.<br/>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Whiteshark.<br/>
		/// </remarks>
		public union ConceptUnion(InputConceptIdentifier, int, InputConceptIdentifiers);

		/// <remarks>
		/// Blockers: 'PlayerConceptInputModifier[]' in Glacier, Incom, Kingston, Walrus, Whiteshark.<br/>
		/// Flags: none in Glacier, Incom, Kingston, Walrus, Whiteshark.<br/>
		/// </remarks>
		IList<IPlayerConceptInputModifier?> Blockers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Concept: 'InputConceptIdentifier' in Glacier, Kingston, 'Int32' in Incom, Walrus, 'InputConceptIdentifiers' in Whiteshark.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Incom, Kingston, Walrus, Whiteshark.<br/>
		/// Default: 2009811455 in Glacier, Incom, Kingston, Walrus, 222 in Whiteshark.<br/>
		/// </remarks>
		ConceptUnion Concept
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Glacier, Incom, Kingston, Walrus, Whiteshark.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Incom, Kingston, Walrus, Whiteshark.<br/>
		/// Default: false in Glacier, Incom, Kingston, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnlyWithGameInput: 'Boolean' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: true in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool OnlyWithGameInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
