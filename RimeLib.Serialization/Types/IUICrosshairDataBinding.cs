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
	/// UICrosshairDataBinding, declared in Havana, MOHW, PVZGW1, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana, MOHW, PVZGW1, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IUICrosshairDataBinding :
		IUIDataBinding
	{
		/// <summary>
		/// The type of UICrosshairDataBinding.Dispersion, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUISimpleDataSource: 'UISimpleDataSource' from Havana, PVZGW1, Warsaw.<br/>
		/// IUIDataSourceInfo: 'UIDataSourceInfo' from MOHW, Venice.<br/>
		/// </remarks>
		public union DispersionUnion(IUISimpleDataSource, IUIDataSourceInfo);

		/// <summary>
		/// The type of UICrosshairDataBinding.Zoomed, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUISimpleDataSource: 'UISimpleDataSource' from Havana, PVZGW1, Warsaw.<br/>
		/// IUIDataSourceInfo: 'UIDataSourceInfo' from MOHW, Venice.<br/>
		/// </remarks>
		public union ZoomedUnion(IUISimpleDataSource, IUIDataSourceInfo);

		/// <summary>
		/// The type of UICrosshairDataBinding.Visibility, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUISimpleDataSource: 'UISimpleDataSource' from Havana, PVZGW1, Warsaw.<br/>
		/// IUIDataSourceInfo: 'UIDataSourceInfo' from MOHW, Venice.<br/>
		/// </remarks>
		public union VisibilityUnion(IUISimpleDataSource, IUIDataSourceInfo);

		/// <remarks>
		/// Dispersion: 'UISimpleDataSource' in Havana, PVZGW1, Warsaw, 'UIDataSourceInfo' in MOHW, Venice.<br/>
		/// Flags: none in Havana, MOHW, PVZGW1, Venice, Warsaw.<br/>
		/// Default: { DataCategory: null, DataKey: 0 } in Havana, PVZGW1, Warsaw, { DataName: "", DataCategory: null, DataKey: 0, UseDirectAccess: false, UpdateOnInitialize: true } in Venice.<br/>
		/// </remarks>
		DispersionUnion Dispersion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Zoomed: 'UISimpleDataSource' in Havana, PVZGW1, Warsaw, 'UIDataSourceInfo' in MOHW, Venice.<br/>
		/// Flags: none in Havana, MOHW, PVZGW1, Venice, Warsaw.<br/>
		/// Default: { DataCategory: null, DataKey: 0 } in Havana, PVZGW1, Warsaw, { DataName: "", DataCategory: null, DataKey: 0, UseDirectAccess: false, UpdateOnInitialize: true } in Venice.<br/>
		/// </remarks>
		ZoomedUnion Zoomed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Visibility: 'UISimpleDataSource' in Havana, PVZGW1, Warsaw, 'UIDataSourceInfo' in MOHW, Venice.<br/>
		/// Flags: none in Havana, MOHW, PVZGW1, Venice, Warsaw.<br/>
		/// Default: { DataCategory: null, DataKey: 0 } in Havana, PVZGW1, Warsaw, { DataName: "", DataCategory: null, DataKey: 0, UseDirectAccess: false, UpdateOnInitialize: true } in Venice.<br/>
		/// </remarks>
		VisibilityUnion Visibility
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DispersionBaseOffset: 'Float32' in Havana, MOHW, PVZGW1, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, MOHW, PVZGW1, Venice, Warsaw.<br/>
		/// Default: 0.0 in Havana, PVZGW1, Venice, Warsaw.<br/>
		/// </remarks>
		float DispersionBaseOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
