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
	/// AbilityOutputItem, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IAbilityOutputItem :
		IBaseOutputItem,
		IBaseOutputItemWithCategoryValue
	{
		/// <remarks>
		/// CategoryValueName: 'CString' in Madden25.<br/>
		/// Flags: LayoutImmutable in Madden25.<br/>
		/// Default: "" in Madden25.<br/>
		/// </remarks>
		new string CategoryValueName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Category: 'AbilityOutputCategory' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0 in Madden25.<br/>
		/// </remarks>
		AbilityOutputCategory Category
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
