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
	/// UICompassDataBinding, declared in Havana, PVZGW1, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana, PVZGW1, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IUICompassDataBinding :
		IUIDataBinding
	{
		/// <summary>
		/// The type of UICompassDataBinding.Heading, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUISimpleDataSource: 'UISimpleDataSource' from Havana, PVZGW1, Warsaw.<br/>
		/// IUIDataSourceInfo: 'UIDataSourceInfo' from Venice.<br/>
		/// </remarks>
		public union HeadingUnion(IUISimpleDataSource, IUIDataSourceInfo);

		/// <summary>
		/// The type of UICompassDataBinding.Objectives, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUISimpleDataSource: 'UISimpleDataSource' from Havana, PVZGW1, Warsaw.<br/>
		/// IUIDataSourceInfo: 'UIDataSourceInfo' from Venice.<br/>
		/// </remarks>
		public union ObjectivesUnion(IUISimpleDataSource, IUIDataSourceInfo);

		/// <summary>
		/// The type of UICompassDataBinding.Visibility, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUISimpleDataSource: 'UISimpleDataSource' from Havana, PVZGW1, Warsaw.<br/>
		/// IUIDataSourceInfo: 'UIDataSourceInfo' from Venice.<br/>
		/// </remarks>
		public union VisibilityUnion(IUISimpleDataSource, IUIDataSourceInfo);

		/// <summary>
		/// The type of UICompassDataBinding.ShowAirRadar, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUISimpleDataSource: 'UISimpleDataSource' from Havana, PVZGW1, Warsaw.<br/>
		/// IUIDataSourceInfo: 'UIDataSourceInfo' from Venice.<br/>
		/// </remarks>
		public union ShowAirRadarUnion(IUISimpleDataSource, IUIDataSourceInfo);

		/// <summary>
		/// The type of UICompassDataBinding.RadarSweepDegree, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUISimpleDataSource: 'UISimpleDataSource' from Havana, PVZGW1, Warsaw.<br/>
		/// IUIDataSourceInfo: 'UIDataSourceInfo' from Venice.<br/>
		/// </remarks>
		public union RadarSweepDegreeUnion(IUISimpleDataSource, IUIDataSourceInfo);

		/// <remarks>
		/// Heading: 'UISimpleDataSource' in Havana, PVZGW1, Warsaw, 'UIDataSourceInfo' in Venice.<br/>
		/// Flags: none in Havana, PVZGW1, Venice, Warsaw.<br/>
		/// Default: { DataCategory: null, DataKey: 0 } in Havana, PVZGW1, Warsaw, { DataName: "", DataCategory: null, DataKey: 0, UseDirectAccess: false, UpdateOnInitialize: true } in Venice.<br/>
		/// </remarks>
		HeadingUnion Heading
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Objectives: 'UISimpleDataSource' in Havana, PVZGW1, Warsaw, 'UIDataSourceInfo' in Venice.<br/>
		/// Flags: none in Havana, PVZGW1, Venice, Warsaw.<br/>
		/// Default: { DataCategory: null, DataKey: 0 } in Havana, PVZGW1, Warsaw, { DataName: "", DataCategory: null, DataKey: 0, UseDirectAccess: false, UpdateOnInitialize: true } in Venice.<br/>
		/// </remarks>
		ObjectivesUnion Objectives
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Visibility: 'UISimpleDataSource' in Havana, PVZGW1, Warsaw, 'UIDataSourceInfo' in Venice.<br/>
		/// Flags: none in Havana, PVZGW1, Venice, Warsaw.<br/>
		/// Default: { DataCategory: null, DataKey: 0 } in Havana, PVZGW1, Warsaw, { DataName: "", DataCategory: null, DataKey: 0, UseDirectAccess: false, UpdateOnInitialize: true } in Venice.<br/>
		/// </remarks>
		VisibilityUnion Visibility
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShowAirRadar: 'UISimpleDataSource' in Havana, PVZGW1, Warsaw, 'UIDataSourceInfo' in Venice.<br/>
		/// Flags: none in Havana, PVZGW1, Venice, Warsaw.<br/>
		/// Default: { DataCategory: null, DataKey: 0 } in Havana, PVZGW1, Warsaw, { DataName: "", DataCategory: null, DataKey: 0, UseDirectAccess: false, UpdateOnInitialize: true } in Venice.<br/>
		/// </remarks>
		ShowAirRadarUnion ShowAirRadar
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RadarSweepDegree: 'UISimpleDataSource' in Havana, PVZGW1, Warsaw, 'UIDataSourceInfo' in Venice.<br/>
		/// Flags: none in Havana, PVZGW1, Venice, Warsaw.<br/>
		/// Default: { DataCategory: null, DataKey: 0 } in Havana, PVZGW1, Warsaw, { DataName: "", DataCategory: null, DataKey: 0, UseDirectAccess: false, UpdateOnInitialize: true } in Venice.<br/>
		/// </remarks>
		RadarSweepDegreeUnion RadarSweepDegree
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
