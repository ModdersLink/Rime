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
	/// GiGridAssetCustomData, declared in Beyond, Excalibur, Kingston, Morrison, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Excalibur, Kingston, Morrison, Roboto, Talladega.<br/>
	/// </remarks>
	public interface IGiGridAssetCustomData
	{
		/// <remarks>
		/// EnlightenAssetData: 'Guid[]' in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Flags: none in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// </remarks>
		IList<Guid> EnlightenAssetData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultProbe: 'Vec[]' in Beyond, Excalibur, Kingston, Morrison, Roboto, Talladega.<br/>
		/// Flags: none in Beyond, Excalibur, Kingston, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		IList<IVec> DefaultProbe
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CellSetData: 'GiGridCellSetCustomData[]' in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// Flags: none in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// </remarks>
		IList<IGiGridCellSetCustomData> CellSetData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GiGridDefaultProbeMode: 'GiGridDefaultProbeMode' in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// Default: 0 in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// </remarks>
		GiGridDefaultProbeMode GiGridDefaultProbeMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SeamlessCells: 'Boolean' in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// Default: false in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// </remarks>
		bool SeamlessCells
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableDynamicUpdates: 'Boolean' in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// Default: false in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// </remarks>
		bool EnableDynamicUpdates
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxDynamicUploadProbeCount: 'UInt32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Kingston.<br/>
		/// </remarks>
		uint MaxDynamicUploadProbeCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
