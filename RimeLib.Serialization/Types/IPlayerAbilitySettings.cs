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
	/// PlayerAbilitySettings, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IPlayerAbilitySettings :
		ISystemSettings
	{
		/// <remarks>
		/// Categories: 'PlayerAbilityCategory[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<IPlayerAbilityCategory?> Categories
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CyclableCategories: 'PlayerAbilityCategory[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<IPlayerAbilityCategory?> CyclableCategories
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlusMenuInputMap: 'PlusMenuSlotCategoryInputMapping[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<IPlusMenuSlotCategoryInputMapping> PlusMenuInputMap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
