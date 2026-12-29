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
	/// PhotoModeSliderWidgetData, declared in Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Roboto.<br/>
	/// </remarks>
	public interface IPhotoModeSliderWidgetData :
		IMenuItemWidgetData
	{
		/// <summary>
		/// The type of PhotoModeSliderWidgetData.IncreaseAction, which differs between games.
		/// </summary>
		/// <remarks>
		/// UIInputAction: 'UIInputAction' from Genesis.<br/>
		/// EntryInputAction: 'EntryInputAction' from Roboto.<br/>
		/// </remarks>
		public union IncreaseActionUnion(UIInputAction, EntryInputAction);

		/// <summary>
		/// The type of PhotoModeSliderWidgetData.DecreaseAction, which differs between games.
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
		/// Max: 'Float32' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: 1.0 in Roboto.<br/>
		/// </remarks>
		float Max
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ValueSetter: 'Float32' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: 0.0 in Roboto.<br/>
		/// </remarks>
		float ValueSetter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Min: 'Float32' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: 0.0 in Roboto.<br/>
		/// </remarks>
		float Min
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Step: 'Float32' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: 0.1 in Roboto.<br/>
		/// </remarks>
		float Step
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
