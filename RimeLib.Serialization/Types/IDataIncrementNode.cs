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
	/// DataIncrementNode, declared in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IDataIncrementNode :
		IUINodeData
	{
		/// <summary>
		/// The type of DataIncrementNode.DataSource, which differs between games.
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
		/// Max: 'Float32' in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Default: 100.0 in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		float Max
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Min: 'Float32' in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Default: 0.0 in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		float Min
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IncrementSize: 'Float32' in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Default: 1.0 in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		float IncrementSize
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
