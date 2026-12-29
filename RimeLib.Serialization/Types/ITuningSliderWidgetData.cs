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
	/// TuningSliderWidgetData, declared in Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Roboto.<br/>
	/// </remarks>
	public interface ITuningSliderWidgetData :
		IMenuItemWidgetData
	{
		/// <summary>
		/// The type of TuningSliderWidgetData.IncreaseAction, which differs between games.
		/// </summary>
		/// <remarks>
		/// UIInputAction: 'UIInputAction' from Genesis.<br/>
		/// EntryInputAction: 'EntryInputAction' from Roboto.<br/>
		/// </remarks>
		public union IncreaseActionUnion(UIInputAction, EntryInputAction);

		/// <summary>
		/// The type of TuningSliderWidgetData.DecreaseAction, which differs between games.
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
		/// Default: 10.0 in Genesis, Roboto.<br/>
		/// </remarks>
		float Max
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Step: 'Float32' in Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 1.0 in Genesis, Roboto.<br/>
		/// </remarks>
		float Step
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RaceVehicleTuningSubCategory: 'Int32' in Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 0 in Genesis, Roboto.<br/>
		/// </remarks>
		int RaceVehicleTuningSubCategory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LabelId: 'CString' in Roboto.<br/>
		/// Flags: LayoutImmutable in Roboto.<br/>
		/// Default: "" in Roboto.<br/>
		/// </remarks>
		string LabelId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RightLabelId: 'CString' in Roboto.<br/>
		/// Flags: LayoutImmutable in Roboto.<br/>
		/// Default: "" in Roboto.<br/>
		/// </remarks>
		string RightLabelId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LeftLabelId: 'CString' in Roboto.<br/>
		/// Flags: LayoutImmutable in Roboto.<br/>
		/// Default: "" in Roboto.<br/>
		/// </remarks>
		string LeftLabelId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
