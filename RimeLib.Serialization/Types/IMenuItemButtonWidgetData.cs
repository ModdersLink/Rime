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
	/// MenuItemButtonWidgetData, declared in Excalibur, Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Roboto.<br/>
	/// </remarks>
	public interface IMenuItemButtonWidgetData :
		IMenuItemWidgetData
	{
		/// <summary>
		/// The type of MenuItemButtonWidgetData.ButtonPressInputAction, which differs between games.
		/// </summary>
		/// <remarks>
		/// EntryInputAction: 'EntryInputAction' from Excalibur, Roboto.<br/>
		/// UIInputAction: 'UIInputAction' from Genesis.<br/>
		/// </remarks>
		public union ButtonPressInputActionUnion(EntryInputAction, UIInputAction);

		/// <remarks>
		/// ButtonPressInputAction: 'EntryInputAction' in Excalibur, Roboto, 'UIInputAction' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: 899534898 in Excalibur, Roboto, 81 in Genesis.<br/>
		/// </remarks>
		ButtonPressInputActionUnion ButtonPressInputAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
