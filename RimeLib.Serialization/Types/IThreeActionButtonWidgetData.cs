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
	/// ThreeActionButtonWidgetData, declared in Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Roboto.<br/>
	/// </remarks>
	public interface IThreeActionButtonWidgetData :
		IMenuItemWidgetData
	{
		/// <summary>
		/// The type of ThreeActionButtonWidgetData.FirstInputAction, which differs between games.
		/// </summary>
		/// <remarks>
		/// UIInputAction: 'UIInputAction' from Genesis.<br/>
		/// EntryInputAction: 'EntryInputAction' from Roboto.<br/>
		/// </remarks>
		public union FirstInputActionUnion(UIInputAction, EntryInputAction);

		/// <summary>
		/// The type of ThreeActionButtonWidgetData.SecondInputAction, which differs between games.
		/// </summary>
		/// <remarks>
		/// UIInputAction: 'UIInputAction' from Genesis.<br/>
		/// EntryInputAction: 'EntryInputAction' from Roboto.<br/>
		/// </remarks>
		public union SecondInputActionUnion(UIInputAction, EntryInputAction);

		/// <summary>
		/// The type of ThreeActionButtonWidgetData.ThirdInputAction, which differs between games.
		/// </summary>
		/// <remarks>
		/// UIInputAction: 'UIInputAction' from Genesis.<br/>
		/// EntryInputAction: 'EntryInputAction' from Roboto.<br/>
		/// </remarks>
		public union ThirdInputActionUnion(UIInputAction, EntryInputAction);

		/// <remarks>
		/// FirstInputAction: 'UIInputAction' in Genesis, 'EntryInputAction' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 0 in Genesis, 899534898 in Roboto.<br/>
		/// </remarks>
		FirstInputActionUnion FirstInputAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SecondInputAction: 'UIInputAction' in Genesis, 'EntryInputAction' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 0 in Genesis, 899534898 in Roboto.<br/>
		/// </remarks>
		SecondInputActionUnion SecondInputAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ThirdInputAction: 'UIInputAction' in Genesis, 'EntryInputAction' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 0 in Genesis, 899534898 in Roboto.<br/>
		/// </remarks>
		ThirdInputActionUnion ThirdInputAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputActive: 'Boolean' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: true in Roboto.<br/>
		/// </remarks>
		bool InputActive
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
