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
	/// UIListDataBinding, declared in Havana, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IUIListDataBinding :
		IUIDataBinding
	{
		/// <remarks>
		/// ListIndex: 'Int32' in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Default: 0 in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		int ListIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ListQuery: 'UIDataSourceInfo' in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Default: { DataName: "", DataCategory: null, DataKey: 0, UseDirectAccess: false, UpdateOnInitialize: true } in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		IUIDataSourceInfo ListQuery
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StaticItems: 'StaticListItem[]' in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		IList<IStaticListItem> StaticItems
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultHighlightedRow: 'DefaultSelectionItem' in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Default: { DefaultSelectionQuery: { DataName: "", DataCategory: null, DataKey: 0, UseDirectAccess: false, UpdateOnInitialize: true }, DefaultSelectionIndex: 0 } in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		IDefaultSelectionItem DefaultHighlightedRow
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RowType: 'UIListRowType' in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, PVZGW2, Warsaw, none in Venice.<br/>
		/// Default: 0 in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		UIListRowType RowType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NavigationType: 'UIListNavigationType' in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, PVZGW2, Warsaw, none in Venice.<br/>
		/// Default: 0 in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		UIListNavigationType NavigationType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NavigationTypeSource: 'UIDataSourceInfo' in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Default: { DataName: "", DataCategory: null, DataKey: 0, UseDirectAccess: false, UpdateOnInitialize: true } in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		IUIDataSourceInfo NavigationTypeSource
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnFocusMode: 'UIListUnFocusMode' in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, PVZGW2, Warsaw, none in Venice.<br/>
		/// Default: 0 in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		UIListUnFocusMode UnFocusMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EmptyRowType: 'UIListEmptyRowType' in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, PVZGW2, Warsaw, none in Venice.<br/>
		/// Default: 2 in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		UIListEmptyRowType EmptyRowType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RowSpacing: 'Int32' in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Default: 0 in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		int RowSpacing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisabledRows: 'CString' in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: LayoutImmutable in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Default: "" in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		string DisabledRows
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SendIndexWithEvent: 'Boolean' in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Default: false in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		bool SendIndexWithEvent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClearListAtNavigationEvent: 'Boolean' in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Default: false in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		bool ClearListAtNavigationEvent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseScrollBar: 'Boolean' in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Default: false in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		bool UseScrollBar
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScreenRotationEnabled: 'Boolean' in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Default: false in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		bool ScreenRotationEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Use3DSelection: 'Boolean' in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Default: false in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		bool Use3DSelection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FireHighlightOnMouseOut: 'Boolean' in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Default: false in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		bool FireHighlightOnMouseOut
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DataIncludesButtonLayout: 'Boolean' in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Default: false in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		bool DataIncludesButtonLayout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Visible: 'Boolean' in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Default: true in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		bool Visible
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpinnerEnabled: 'Boolean' in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Default: false in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		bool SpinnerEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HighLightOnUpdate: 'Boolean' in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Default: true in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		bool HighLightOnUpdate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableScaleToText: 'Boolean' in Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Default: true in Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// </remarks>
		bool EnableScaleToText
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableItemCaching: 'Boolean' in Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Default: false in Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// </remarks>
		bool DisableItemCaching
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisplayDisabledItems: 'Boolean' in Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Default: false in Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// </remarks>
		bool DisplayDisabledItems
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Refresh: 'UIDataSourceInfo' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { DataCategory: null, DataKey: 0 } in NFS12.<br/>
		/// </remarks>
		IUIDataSourceInfo Refresh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Items: 'UIListItem[]' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IList<IUIListItem> Items
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DynamicItems: 'UIDataSourceInfo' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { DataCategory: null, DataKey: 0 } in NFS12.<br/>
		/// </remarks>
		IUIDataSourceInfo DynamicItems
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HighlightUpdateSource: 'UIDataSourceInfo' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { DataCategory: null, DataKey: 0 } in NFS12.<br/>
		/// </remarks>
		IUIDataSourceInfo HighlightUpdateSource
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HorizontalOffset: 'UIDataSourceInfo' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { DataCategory: null, DataKey: 0 } in NFS12.<br/>
		/// </remarks>
		IUIDataSourceInfo HorizontalOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RefreshKey: 'UIDataSourceInfo' in PVZGW1, PVZGW2.<br/>
		/// Flags: none in PVZGW1, PVZGW2.<br/>
		/// Default: { DataName: "", DataCategory: null, DataKey: 0, UseDirectAccess: false, UpdateOnInitialize: true } in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		IUIDataSourceInfo RefreshKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MouseClickHighlight: 'Boolean' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2.<br/>
		/// Default: false in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		bool MouseClickHighlight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowDisabledItemSelection: 'Boolean' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2.<br/>
		/// Default: false in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		bool AllowDisabledItemSelection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsPurchaseList: 'Boolean' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2.<br/>
		/// Default: false in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		bool IsPurchaseList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KeepScrollOffset: 'Boolean' in Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Venice.<br/>
		/// Default: false in Venice.<br/>
		/// </remarks>
		bool KeepScrollOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
