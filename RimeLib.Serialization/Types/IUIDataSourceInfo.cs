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
	/// UIDataSourceInfo, declared in Casablanca, DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IUIDataSourceInfo
	{
		/// <summary>
		/// The type of UIDataSourceInfo.DataCategory, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUIComponentData?: 'UIComponentData' from Casablanca, DAI, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union DataCategoryUnion(IUIComponentData?, IDataContainer?);

		/// <remarks>
		/// DataName: 'CString' in Casablanca, DAI, Havana, Jupiter, MOHW, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: LayoutImmutable in Casablanca, DAI, Havana, Jupiter, MOHW, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Default: "" in Casablanca, DAI, Havana, Jupiter, MOHW, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		string DataName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DataCategory: 'UIComponentData' in Casablanca, DAI, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Venice, Warsaw, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Casablanca, DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		DataCategoryUnion DataCategory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DataKey: 'Int32' in Casablanca, DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Default: 0 in Casablanca, DAI, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		int DataKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseDirectAccess: 'Boolean' in Casablanca, DAI, Havana, Jupiter, MOHW, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, Jupiter, MOHW, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Default: false in Casablanca, DAI, Havana, Jupiter, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		bool UseDirectAccess
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpdateOnInitialize: 'Boolean' in Casablanca, DAI, Havana, Jupiter, MOHW, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, Jupiter, MOHW, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Default: true in Casablanca, DAI, Havana, Jupiter, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		bool UpdateOnInitialize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
