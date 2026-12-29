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
	/// UIHUDMessageBinding, declared in DAI, Havana, MOHW, PVZGW1, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI, Havana, MOHW, PVZGW1, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IUIHUDMessageBinding :
		IUIDataBinding
	{
		/// <summary>
		/// The type of UIHUDMessageBinding.MessageQuery, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUIDataSourceInfo: 'UIDataSourceInfo' from DAI, MOHW, Venice.<br/>
		/// IUISimpleDataSource: 'UISimpleDataSource' from Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		public union MessageQueryUnion(IUIDataSourceInfo, IUISimpleDataSource);

		/// <summary>
		/// The type of UIHUDMessageBinding.VisibilityQuery, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUIDataSourceInfo: 'UIDataSourceInfo' from DAI, MOHW, Venice.<br/>
		/// IUISimpleDataSource: 'UISimpleDataSource' from Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		public union VisibilityQueryUnion(IUIDataSourceInfo, IUISimpleDataSource);

		/// <remarks>
		/// MessageQuery: 'UIDataSourceInfo' in DAI, MOHW, Venice, 'UISimpleDataSource' in Havana, PVZGW1, Warsaw.<br/>
		/// Flags: none in DAI, Havana, MOHW, PVZGW1, Venice, Warsaw.<br/>
		/// Default: { DataName: "", DataCategory: null, DataKey: 0, UseDirectAccess: false, UpdateOnInitialize: true } in DAI, Venice, { DataCategory: null, DataKey: 0 } in Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		MessageQueryUnion MessageQuery
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VisibilityQuery: 'UIDataSourceInfo' in DAI, MOHW, Venice, 'UISimpleDataSource' in Havana, PVZGW1, Warsaw.<br/>
		/// Flags: none in DAI, Havana, MOHW, PVZGW1, Venice, Warsaw.<br/>
		/// Default: { DataName: "", DataCategory: null, DataKey: 0, UseDirectAccess: false, UpdateOnInitialize: true } in DAI, Venice, { DataCategory: null, DataKey: 0 } in Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		VisibilityQueryUnion VisibilityQuery
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NumberOfRows: 'Int32' in DAI, Havana, MOHW, PVZGW1, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, MOHW, PVZGW1, Venice, Warsaw.<br/>
		/// Default: 1 in DAI, Havana, PVZGW1, Venice, Warsaw.<br/>
		/// </remarks>
		int NumberOfRows
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
