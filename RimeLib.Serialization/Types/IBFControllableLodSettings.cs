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
	/// BFControllableLodSettings, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IBFControllableLodSettings :
		ISystemSettings
	{
		/// <remarks>
		/// BFLOD3DCone: 'BFLodSettings' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { MaxCameraFoVInDegrees: 100.0, HighFreqRadius: 60.0, PreferredBatchSize: 0, LowFreqFoVInDegrees: 180.0, MediumFreqRadius: 100.0, NearMediumFreqRadius: 30.0, RecentShooterHighLodDistance: 60.0, DefaultCameraFoVInDegrees: 59.0, MediumFreqFoVInDegrees: 100.0, LongDistanceObjectsHighLodDistance: 200.0, PositiveZoomScale: 4.0, LowFreqRadius: 160.0, NearHighFreqRadius: 15.0, LongDistanceObjectsMediumLodDistance: 350.0, NegativeZoomScale: 0.5, MinCameraFoVInDegrees: 9.0, RecentShooterMediumLodDistance: 300.0, NearLowFreqRadius: 50.0, HighFreqFoVInDegrees: 60.0, UseJobifiedBatches: false } in Glacier.<br/>
		/// </remarks>
		IBFLodSettings BFLOD3DCone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
