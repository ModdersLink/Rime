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
	/// UIWidgetPathBinding, declared in DAI, Havana, MOHW, PVZGW1, PVZGW2, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI, Havana, MOHW, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IUIWidgetPathBinding :
		IUIDataBinding
	{
		/// <summary>
		/// The type of UIWidgetPathBinding.WidgetPathQuery, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUIDataSourceInfo: 'UIDataSourceInfo' from DAI, MOHW, Venice.<br/>
		/// IUISimpleDataSource: 'UISimpleDataSource' from Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// </remarks>
		public union WidgetPathQueryUnion(IUIDataSourceInfo, IUISimpleDataSource);

		/// <remarks>
		/// WidgetPathQuery: 'UIDataSourceInfo' in DAI, MOHW, Venice, 'UISimpleDataSource' in Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Flags: none in DAI, Havana, MOHW, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Default: { DataName: "", DataCategory: null, DataKey: 0, UseDirectAccess: false, UpdateOnInitialize: true } in DAI, Venice, { DataCategory: null, DataKey: 0 } in Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// </remarks>
		WidgetPathQueryUnion WidgetPathQuery
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Visibility: 'UIDataSourceInfo' in DAI, Havana, MOHW, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: none in DAI, Havana, MOHW, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Default: { DataName: "", DataCategory: null, DataKey: 0, UseDirectAccess: false, UpdateOnInitialize: true } in DAI, Havana, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		IUIDataSourceInfo Visibility
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
