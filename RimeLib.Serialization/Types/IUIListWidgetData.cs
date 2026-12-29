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
	/// UIListWidgetData, declared in PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IUIListWidgetData :
		IPVZUIWidgetEntityData,
		IPVZUILegacyAutoWidgetEntityData
	{
		/// <summary>
		/// The type of UIListWidgetData.DynamicRow_Template, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUIWidgetBlueprint?: 'UIWidgetBlueprint' from PVZGW2.<br/>
		/// IRimeWidgetBlueprint?: 'RimeWidgetBlueprint' from PVZGW3.<br/>
		/// </remarks>
		public union DynamicRow_TemplateUnion(IUIWidgetBlueprint?, IRimeWidgetBlueprint?);

		/// <summary>
		/// The type of UIListWidgetData.IncreaseIndexButton, which differs between games.
		/// </summary>
		/// <remarks>
		/// UIInputAction: 'UIInputAction' from PVZGW2.<br/>
		/// ButtonEnum: 'ButtonEnum' from PVZGW3.<br/>
		/// </remarks>
		public union IncreaseIndexButtonUnion(UIInputAction, ButtonEnum);

		/// <summary>
		/// The type of UIListWidgetData.DecreaseIndexButton, which differs between games.
		/// </summary>
		/// <remarks>
		/// UIInputAction: 'UIInputAction' from PVZGW2.<br/>
		/// ButtonEnum: 'ButtonEnum' from PVZGW3.<br/>
		/// </remarks>
		public union DecreaseIndexButtonUnion(UIInputAction, ButtonEnum);

		/// <summary>
		/// The type of UIListWidgetData.SelectButton, which differs between games.
		/// </summary>
		/// <remarks>
		/// UIInputAction: 'UIInputAction' from PVZGW2.<br/>
		/// ButtonEnum: 'ButtonEnum' from PVZGW3.<br/>
		/// </remarks>
		public union SelectButtonUnion(UIInputAction, ButtonEnum);

		/// <remarks>
		/// DynamicRow_Template: 'UIWidgetBlueprint' in PVZGW2, 'RimeWidgetBlueprint' in PVZGW3.<br/>
		/// Flags: none in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		DynamicRow_TemplateUnion DynamicRow_Template
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DynamicRowCount: 'Int32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		int DynamicRowCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Rows: 'ListRow[]' in PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IList<IListRow?> Rows
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IncreaseIndexButton: 'UIInputAction' in PVZGW2, 'ButtonEnum' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 1 in PVZGW2, 13 in PVZGW3.<br/>
		/// </remarks>
		IncreaseIndexButtonUnion IncreaseIndexButton
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DecreaseIndexButton: 'UIInputAction' in PVZGW2, 'ButtonEnum' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 0 in PVZGW2, 12 in PVZGW3.<br/>
		/// </remarks>
		DecreaseIndexButtonUnion DecreaseIndexButton
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelectButton: 'UIInputAction' in PVZGW2, 'ButtonEnum' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 9 in PVZGW2, 0 in PVZGW3.<br/>
		/// </remarks>
		SelectButtonUnion SelectButton
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InitialIndex: 'Int32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		int InitialIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NumItemsToDisplay: 'UInt32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		uint NumItemsToDisplay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DataIndex: 'Int32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		int DataIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasFocus: 'Boolean' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: true in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool HasFocus
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CanUseMouseWheelPastEnd: 'Boolean' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: false in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool CanUseMouseWheelPastEnd
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShouldWrap: 'Boolean' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: true in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool ShouldWrap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReverseDrawOrder: 'Boolean' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: false in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool ReverseDrawOrder
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SetInitialIndexOnValueChanged: 'Boolean' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: false in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool SetInitialIndexOnValueChanged
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
