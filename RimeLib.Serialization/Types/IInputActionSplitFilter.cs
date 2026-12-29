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
	/// InputActionSplitFilter, declared in Incom, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Incom, Walrus, Blittable | ValueType in Whiteshark.<br/>
	/// </remarks>
	public interface IInputActionSplitFilter
	{
		/// <summary>
		/// The type of InputActionSplitFilter.Concept, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Incom, Walrus.<br/>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Whiteshark.<br/>
		/// </remarks>
		public union ConceptUnion(int, InputConceptIdentifiers);

		/// <remarks>
		/// TimeLimit: 'Float32' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: 0.1 in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		float TimeLimit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Concept: 'Int32' in Incom, Walrus, 'InputConceptIdentifiers' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: 2009811455 in Incom, Walrus, 222 in Whiteshark.<br/>
		/// </remarks>
		ConceptUnion Concept
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// QuickAction: 'Int32' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: 899534898 in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		int QuickAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HoldAction: 'Int32' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: 899534898 in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		int HoldAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
