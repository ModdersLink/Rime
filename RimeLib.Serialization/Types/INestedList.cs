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
	/// NestedList, declared in Havana, PVZGW1, PVZGW2, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
	/// </remarks>
	public interface INestedList
	{
		/// <remarks>
		/// Label: 'CString' in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: LayoutImmutable in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Default: "" in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		string Label
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Index: 'CString' in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: LayoutImmutable in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Default: "" in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		string Index
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ListDataSource: 'UIDataSourceInfo' in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Default: { DataName: "", DataCategory: null, DataKey: 0, UseDirectAccess: false, UpdateOnInitialize: true } in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		IUIDataSourceInfo ListDataSource
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DynamicShowList: 'UIDataSourceInfo' in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Default: { DataName: "", DataCategory: null, DataKey: 0, UseDirectAccess: false, UpdateOnInitialize: true } in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		IUIDataSourceInfo DynamicShowList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StaticItems: 'CString[]' in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		IList<string> StaticItems
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultHighlighted: 'DefaultSelectionItem' in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Default: { DefaultSelectionQuery: { DataName: "", DataCategory: null, DataKey: 0, UseDirectAccess: false, UpdateOnInitialize: true }, DefaultSelectionIndex: 0 } in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		IDefaultSelectionItem DefaultHighlighted
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RowType: 'UIListRowType' in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, PVZGW2, Warsaw, none in Venice.<br/>
		/// Default: 8 in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		UIListRowType RowType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseAsNormalListRows: 'Boolean' in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Default: false in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		bool UseAsNormalListRows
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HiddenOnPC: 'Boolean' in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Default: false in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		bool HiddenOnPC
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HiddenOnXenon: 'Boolean' in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Default: false in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		bool HiddenOnXenon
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
		/// HiddenOnPS3: 'Boolean' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2.<br/>
		/// Default: false in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		bool HiddenOnPS3
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HiddenOnGen4a: 'Boolean' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2.<br/>
		/// Default: false in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		bool HiddenOnGen4a
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HiddenOnGen4b: 'Boolean' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2.<br/>
		/// Default: false in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		bool HiddenOnGen4b
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShowOnlyFE: 'Boolean' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2.<br/>
		/// Default: false in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		bool ShowOnlyFE
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
