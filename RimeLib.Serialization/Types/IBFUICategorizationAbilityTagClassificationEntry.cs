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
	/// BFUICategorizationAbilityTagClassificationEntry, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IBFUICategorizationAbilityTagClassificationEntry
	{
		/// <remarks>
		/// AbilityTagData: 'BFUICategorizationAbilityTagClassificationEntryData[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<IBFUICategorizationAbilityTagClassificationEntryData> AbilityTagData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EraTag: 'PackedEnumerationInt' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// Default: { Item: null } in Kingston.<br/>
		/// </remarks>
		IPackedEnumerationInt EraTag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
