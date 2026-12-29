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
	/// SurfaceNoiseControllerData, declared in Contact, DAI, NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI, NFS12.<br/>
	/// </remarks>
	public interface ISurfaceNoiseControllerData :
		INoiseControllerData
	{
		/// <summary>
		/// The type of SurfaceNoiseControllerData.FreqCurveParams, which differs between games.
		/// </summary>
		/// <remarks>
		/// ICinebotCurveData?: 'CinebotCurveData' from Contact, DAI.<br/>
		/// ICurveData?: 'CurveData' from NFS12.<br/>
		/// </remarks>
		public union FreqCurveParamsUnion(ICinebotCurveData?, ICurveData?);

		/// <remarks>
		/// FreqCurveParams: 'CinebotCurveData' in Contact, DAI, 'CurveData' in NFS12.<br/>
		/// Flags: none in Contact, DAI, NFS12.<br/>
		/// </remarks>
		FreqCurveParamsUnion FreqCurveParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SurfaceNoise: 'Float32' in Contact, DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI.<br/>
		/// Default: 0.0 in Contact, DAI.<br/>
		/// </remarks>
		float SurfaceNoise
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
