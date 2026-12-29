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
	/// DiceEntityIdComponentData, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IDiceEntityIdComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// DynamicCategories: 'DiceEntityCategoryChoiceList' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Categories: null } in Glacier.<br/>
		/// </remarks>
		IDiceEntityCategoryChoiceList DynamicCategories
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Categories: 'DiceEntityCategory[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<IDiceEntityCategory> Categories
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
