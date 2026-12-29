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
	/// UIWeaponAccessoryCategoryDescription, declared in Havana.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana.<br/>
	/// </remarks>
	public interface IUIWeaponAccessoryCategoryDescription :
		IUIWeaponAccessoryDescription
	{
		/// <remarks>
		/// FormatSid: 'CString' in Havana.<br/>
		/// Flags: LayoutImmutable in Havana.<br/>
		/// Default: "ID_M_CATEGORY_PURCHASEABLE_FORMATTED" in Havana.<br/>
		/// </remarks>
		string FormatSid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
