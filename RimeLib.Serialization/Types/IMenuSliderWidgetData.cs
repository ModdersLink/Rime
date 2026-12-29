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
	/// MenuSliderWidgetData, declared in Excalibur, Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Roboto.<br/>
	/// Default of MenuItemWidgetData.RepeatInputTime: 0.05 in Roboto.<br/>
	/// Default of MenuItemWidgetData.RepeatInputDelay: 0.05 in Roboto.<br/>
	/// </remarks>
	public interface IMenuSliderWidgetData :
		IMenuItemWidgetData
	{
		/// <summary>
		/// The type of MenuSliderWidgetData.IncreaseAction, which differs between games.
		/// </summary>
		/// <remarks>
		/// UIInputAction: 'UIInputAction' from Genesis.<br/>
		/// EntryInputAction: 'EntryInputAction' from Roboto.<br/>
		/// </remarks>
		public union IncreaseActionUnion(UIInputAction, EntryInputAction);

		/// <summary>
		/// The type of MenuSliderWidgetData.DecreaseAction, which differs between games.
		/// </summary>
		/// <remarks>
		/// UIInputAction: 'UIInputAction' from Genesis.<br/>
		/// EntryInputAction: 'EntryInputAction' from Roboto.<br/>
		/// </remarks>
		public union DecreaseActionUnion(UIInputAction, EntryInputAction);

		/// <remarks>
		/// IncreaseAction: 'UIInputAction' in Genesis, 'EntryInputAction' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 0 in Genesis, Roboto.<br/>
		/// </remarks>
		IncreaseActionUnion IncreaseAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DecreaseAction: 'UIInputAction' in Genesis, 'EntryInputAction' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 0 in Genesis, Roboto.<br/>
		/// </remarks>
		DecreaseActionUnion DecreaseAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Min: 'Float32' in Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 0.0 in Genesis, Roboto.<br/>
		/// </remarks>
		float Min
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Max: 'Float32' in Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 1.0 in Genesis, Roboto.<br/>
		/// </remarks>
		float Max
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Value: 'Float32' in Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 0.0 in Genesis, Roboto.<br/>
		/// </remarks>
		float Value
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
