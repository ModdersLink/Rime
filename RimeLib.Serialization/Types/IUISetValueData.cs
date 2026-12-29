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
	/// UISetValueData, declared in Casablanca, DAI, Havana, Jupiter, MOHW, PVZGW1, PVZGW2, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, DAI, Havana, Jupiter, MOHW, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IUISetValueData :
		IEntityData
	{
		/// <summary>
		/// The type of UISetValueData.DataSource, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUISimpleDataSource: 'UISimpleDataSource' from Casablanca, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// IUIDataSourceInfo: 'UIDataSourceInfo' from Jupiter, MOHW, Venice.<br/>
		/// </remarks>
		public union DataSourceUnion(IUISimpleDataSource, IUIDataSourceInfo);

		/// <remarks>
		/// DataSource: 'UISimpleDataSource' in Casablanca, DAI, Havana, PVZGW1, PVZGW2, Warsaw, 'UIDataSourceInfo' in Jupiter, MOHW, Venice.<br/>
		/// Flags: none in Casablanca, DAI, Havana, Jupiter, MOHW, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Default: { DataCategory: null, DataKey: 0 } in Casablanca, DAI, Havana, PVZGW1, PVZGW2, Warsaw, { DataName: "", DataCategory: null, DataKey: 0, UseDirectAccess: false, UpdateOnInitialize: true } in Jupiter, Venice.<br/>
		/// </remarks>
		DataSourceUnion DataSource
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IntValue: 'Int32' in Casablanca, DAI, Havana, Jupiter, MOHW, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, Jupiter, MOHW, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Default: 1 in Casablanca, DAI, Havana, Jupiter, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		int IntValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FloatValue: 'Float32' in Casablanca, DAI, Havana, Jupiter, MOHW, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, Jupiter, MOHW, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Default: 1.0 in Casablanca, DAI, Havana, Jupiter, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		float FloatValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StringValue: 'CString' in Casablanca, DAI, Havana, Jupiter, MOHW, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: LayoutImmutable in Casablanca, DAI, Havana, Jupiter, MOHW, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Default: "" in Casablanca, DAI, Havana, Jupiter, MOHW, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		string StringValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoolValue: 'Boolean' in Casablanca, DAI, Havana, Jupiter, MOHW, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, Jupiter, MOHW, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// Default: true in Casablanca, DAI, Havana, Jupiter, PVZGW1, PVZGW2, Venice, Warsaw.<br/>
		/// </remarks>
		bool BoolValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllLocalPlayers: 'Boolean' in Casablanca, PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, PVZGW1, PVZGW2.<br/>
		/// Default: false in Casablanca, PVZGW1, PVZGW2.<br/>
		/// </remarks>
		bool AllLocalPlayers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideLocalPlayerIndex: 'LocalPlayerIndex' in PVZGW1.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1.<br/>
		/// Default: 255 in PVZGW1.<br/>
		/// </remarks>
		LocalPlayerIndex OverrideLocalPlayerIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
