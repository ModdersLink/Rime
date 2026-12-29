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
	/// BFInputRestrictionEntityData, declared in Casablanca, Havana, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Havana, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface IBFInputRestrictionEntityData :
		IEntityData
	{
		/// <remarks>
		/// InputConcepts: 'InputConceptIdentifiers[]' in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// Flags: none in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// </remarks>
		IList<InputConceptIdentifiers> InputConcepts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
