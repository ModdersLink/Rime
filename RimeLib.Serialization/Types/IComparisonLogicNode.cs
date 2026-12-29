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
	/// ComparisonLogicNode, declared in DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IComparisonLogicNode :
		IUINodeData
	{
		/// <summary>
		/// The type of ComparisonLogicNode.In, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUINodePort?: 'UINodePort' from DAI, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union InUnion(IUINodePort?, IDataContainer?);

		/// <summary>
		/// The type of ComparisonLogicNode.Outputs, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IUINodePort?&gt;: 'UINodePort[]' from DAI, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// IList&lt;IDataContainer?&gt;: 'DataContainer[]' from MOHW.<br/>
		/// </remarks>
		public union OutputsUnion(IList<IUINodePort?>, IList<IDataContainer?>);

		/// <summary>
		/// The type of ComparisonLogicNode.DataSourceInfo, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUISimpleDataSource: 'UISimpleDataSource' from DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// IUIDataSourceInfo: 'UIDataSourceInfo' from Jupiter, MOHW, NFS12, Venice.<br/>
		/// </remarks>
		public union DataSourceInfoUnion(IUISimpleDataSource, IUIDataSourceInfo);

		/// <remarks>
		/// In: 'UINodePort' in DAI, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, 'DataContainer' in MOHW.<br/>
		/// Flags: none in DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		InUnion In
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Outputs: 'UINodePort[]' in DAI, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, 'DataContainer[]' in MOHW.<br/>
		/// Flags: none in DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		OutputsUnion Outputs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DataSourceInfo: 'UISimpleDataSource' in DAI, Havana, PVZGW1, PVZGW2, Warsaw, 'UIDataSourceInfo' in Jupiter, MOHW, NFS12, Venice.<br/>
		/// Flags: none in DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Default: { DataCategory: null, DataKey: 0 } in DAI, Havana, NFS12, PVZGW1, PVZGW2, Warsaw, { DataName: "", DataCategory: null, DataKey: 0, UseDirectAccess: false, UpdateOnInitialize: true } in Jupiter, Venice.<br/>
		/// </remarks>
		DataSourceInfoUnion DataSourceInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkipFractionals: 'Boolean' in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Default: false in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		bool SkipFractionals
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Else: 'DataContainer' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IDataContainer? Else
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
