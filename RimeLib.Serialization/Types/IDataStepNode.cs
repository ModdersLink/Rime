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
	/// DataStepNode, declared in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IDataStepNode :
		IUINodeData
	{
		/// <summary>
		/// The type of DataStepNode.CurrentStepDataSource, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUISimpleDataSource: 'UISimpleDataSource' from DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// IUIDataSourceInfo: 'UIDataSourceInfo' from Jupiter, Venice.<br/>
		/// </remarks>
		public union CurrentStepDataSourceUnion(IUISimpleDataSource, IUIDataSourceInfo);

		/// <summary>
		/// The type of DataStepNode.DataSource, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUISimpleDataSource: 'UISimpleDataSource' from DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// IUIDataSourceInfo: 'UIDataSourceInfo' from Jupiter, Venice.<br/>
		/// </remarks>
		public union DataSourceUnion(IUISimpleDataSource, IUIDataSourceInfo);

		/// <remarks>
		/// In: 'UINodePort' in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: none in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		IUINodePort? In
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Out: 'UINodePort' in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: none in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		IUINodePort? Out
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Steps: 'Float32[]' in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: none in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		IList<float> Steps
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrentStepDataSource: 'UISimpleDataSource' in DAI, Havana, PVZGW1, PVZGW2, Warsaw, 'UIDataSourceInfo' in Jupiter, Venice.<br/>
		/// Flags: none in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Default: { DataCategory: null, DataKey: 0 } in DAI, Havana, PVZGW1, PVZGW2, Warsaw, { DataName: "", DataCategory: null, DataKey: 0, UseDirectAccess: false, UpdateOnInitialize: true } in Jupiter, Venice.<br/>
		/// </remarks>
		CurrentStepDataSourceUnion CurrentStepDataSource
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DataSource: 'UISimpleDataSource' in DAI, Havana, PVZGW1, PVZGW2, Warsaw, 'UIDataSourceInfo' in Jupiter, Venice.<br/>
		/// Flags: none in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Default: { DataCategory: null, DataKey: 0 } in DAI, Havana, PVZGW1, PVZGW2, Warsaw, { DataName: "", DataCategory: null, DataKey: 0, UseDirectAccess: false, UpdateOnInitialize: true } in Jupiter, Venice.<br/>
		/// </remarks>
		DataSourceUnion DataSource
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
