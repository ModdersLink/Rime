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
	/// IconSettings, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// Default of SystemSettings.Name: "IconSettings" in Contact.<br/>
	/// </remarks>
	public interface IIconSettings :
		ISystemSettings
	{
		/// <remarks>
		/// SaveIconData: 'IconDataSet' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { IconPath: "", Position: 3, ScreenOffset: { x: 48.0, y: 48.0 } } in Contact.<br/>
		/// </remarks>
		IIconDataSet SaveIconData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LoadIconData: 'IconDataSet' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { IconPath: "", Position: 3, ScreenOffset: { x: 48.0, y: 48.0 } } in Contact.<br/>
		/// </remarks>
		IIconDataSet LoadIconData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawEnable: 'Boolean' in Contact.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in Contact.<br/>
		/// Default: true in Contact.<br/>
		/// </remarks>
		bool DrawEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
