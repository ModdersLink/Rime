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
	/// StaticListItem, declared in Havana, PVZGW1, PVZGW2, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IStaticListItem
	{
		/// <summary>
		/// The type of StaticListItem.DynamicDisable, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUISimpleDataSource: 'UISimpleDataSource' from Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// IUIDataSourceInfo: 'UIDataSourceInfo' from Venice.<br/>
		/// </remarks>
		public union DynamicDisableUnion(IUISimpleDataSource, IUIDataSourceInfo);

		/// <summary>
		/// The type of StaticListItem.DynamicNewContent, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUISimpleDataSource: 'UISimpleDataSource' from Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// IUIDataSourceInfo: 'UIDataSourceInfo' from Venice.<br/>
		/// </remarks>
		public union DynamicNewContentUnion(IUISimpleDataSource, IUIDataSourceInfo);

		/// <remarks>
		/// ItemName: 'CString' in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: LayoutImmutable in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Default: "" in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		string ItemName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ItemIndex: 'CString' in Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Flags: LayoutImmutable in Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Default: "" in Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// </remarks>
		string ItemIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DynamicDisable: 'UISimpleDataSource' in Havana, PVZGW1, PVZGW2, Warsaw, 'UIDataSourceInfo' in Venice.<br/>
		/// Flags: none in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Default: { DataCategory: null, DataKey: 0 } in Havana, PVZGW1, PVZGW2, Warsaw, { DataName: "", DataCategory: null, DataKey: 0, UseDirectAccess: false, UpdateOnInitialize: true } in Venice.<br/>
		/// </remarks>
		DynamicDisableUnion DynamicDisable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DynamicNewContent: 'UISimpleDataSource' in Havana, PVZGW1, PVZGW2, Warsaw, 'UIDataSourceInfo' in Venice.<br/>
		/// Flags: none in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Default: { DataCategory: null, DataKey: 0 } in Havana, PVZGW1, PVZGW2, Warsaw, { DataName: "", DataCategory: null, DataKey: 0, UseDirectAccess: false, UpdateOnInitialize: true } in Venice.<br/>
		/// </remarks>
		DynamicNewContentUnion DynamicNewContent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AppendPlatformToSID: 'Boolean' in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Default: false in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		bool AppendPlatformToSID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExcludeInRetail: 'Boolean' in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Default: false in Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		bool ExcludeInRetail
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DynamicHide: 'UISimpleDataSource' in PVZGW1, PVZGW2.<br/>
		/// Flags: none in PVZGW1, PVZGW2.<br/>
		/// Default: { DataCategory: null, DataKey: 0 } in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		IUISimpleDataSource DynamicHide
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlatformExclusions: 'PlatformExclusions' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable in PVZGW1, PVZGW2.<br/>
		/// Default: { PS3: false, PS4: false, XBox360: false, XBoxOne: false, Win32: false } in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		IPlatformExclusions PlatformExclusions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
