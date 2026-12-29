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
	/// DataSetNode, declared in DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IDataSetNode :
		IUINodeData
	{
		/// <summary>
		/// The type of DataSetNode.In, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUINodePort?: 'UINodePort' from DAI, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union InUnion(IUINodePort?, IDataContainer?);

		/// <summary>
		/// The type of DataSetNode.Out, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUINodePort?: 'UINodePort' from DAI, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union OutUnion(IUINodePort?, IDataContainer?);

		/// <summary>
		/// The type of DataSetNode.DataSource, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUISimpleDataSource: 'UISimpleDataSource' from DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// IUIDataSourceInfo: 'UIDataSourceInfo' from Jupiter, MOHW, NFS12, Venice.<br/>
		/// </remarks>
		public union DataSourceUnion(IUISimpleDataSource, IUIDataSourceInfo);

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
		/// Out: 'UINodePort' in DAI, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, 'DataContainer' in MOHW.<br/>
		/// Flags: none in DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		OutUnion Out
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Param: 'CString' in DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: LayoutImmutable in DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Default: "" in DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		string Param
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AssetParam: 'Asset' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IAsset? AssetParam
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParamType: 'DataSetParamType' in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Default: 0 in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Warsaw.<br/>
		/// </remarks>
		DataSetParamType ParamType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DataSource: 'UISimpleDataSource' in DAI, Havana, PVZGW1, PVZGW2, Warsaw, 'UIDataSourceInfo' in Jupiter, MOHW, NFS12, Venice.<br/>
		/// Flags: none in DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Default: { DataCategory: null, DataKey: 0 } in DAI, Havana, NFS12, PVZGW1, PVZGW2, Warsaw, { DataName: "", DataCategory: null, DataKey: 0, UseDirectAccess: false, UpdateOnInitialize: true } in Jupiter, Venice.<br/>
		/// </remarks>
		DataSourceUnion DataSource
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DoNotCacheData: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: false in DAI.<br/>
		/// </remarks>
		bool DoNotCacheData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SetToEmptyString: 'Boolean' in DAI, Havana, Jupiter, MOHW, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, Jupiter, MOHW, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Default: false in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		bool SetToEmptyString
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceUpdate: 'Boolean' in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Default: false in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		bool ForceUpdate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
