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
	/// AlternateLineReferences, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond.<br/>
	/// </remarks>
	public interface IAlternateLineReferences
	{
		/// <remarks>
		/// Conditions: 'FC_ConversationBoolProvider[]' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IList<IFC_ConversationBoolProvider?> Conditions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DialogueRef: 'BreakableReference' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// Default: { ResolvedReference: null } in Beyond.<br/>
		/// </remarks>
		IBreakableReference DialogueRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
