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
	/// UINestedListDataBinding, declared in Havana, PVZGW1, PVZGW2, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IUINestedListDataBinding :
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
		/// NestedLists: 'NestedList[]' in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		IList<INestedList> NestedLists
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
		/// SelectorWidth: 'Int32' in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Default: 200 in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		int SelectorWidth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Visibility: 'UIDataSourceInfo' in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Default: { DataName: "", DataCategory: null, DataKey: 0, UseDirectAccess: false, UpdateOnInitialize: true } in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		IUIDataSourceInfo Visibility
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
		/// InvertVisible: 'Boolean' in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Default: false in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		bool InvertVisible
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
		/// SendLabelWithStaticItems: 'Boolean' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2.<br/>
		/// Default: false in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		bool SendLabelWithStaticItems
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisplayDisabledItems: 'Boolean' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2.<br/>
		/// Default: false in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		bool DisplayDisabledItems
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
