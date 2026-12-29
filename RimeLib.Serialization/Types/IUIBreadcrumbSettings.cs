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
	/// UIBreadcrumbSettings, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// Default of SystemSettings.Name: "UIBreadcrumbSettings" in Contact.<br/>
	/// </remarks>
	public interface IUIBreadcrumbSettings :
		ISystemSettings
	{
		/// <remarks>
		/// SeparatorString: 'LocalizedStringReference' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { StringId: 0 } in Contact.<br/>
		/// </remarks>
		ILocalizedStringReference SeparatorString
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
