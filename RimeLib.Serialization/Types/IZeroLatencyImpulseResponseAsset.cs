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
	/// ZeroLatencyImpulseResponseAsset, declared in Beyond, Excalibur, Kingston, Morrison, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Excalibur, Kingston, Morrison, Roboto.<br/>
	/// </remarks>
	public interface IZeroLatencyImpulseResponseAsset :
		ISoundDataAsset,
		IReverbDataAsset
	{
		/// <remarks>
		/// DynamicCutoffThreshold: 'Float32' in Beyond, Excalibur, Kingston, Morrison, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, Roboto.<br/>
		/// Default: -120.0 in Beyond, Excalibur, Kingston, Morrison, Roboto.<br/>
		/// </remarks>
		float DynamicCutoffThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZeroLatency: 'Boolean' in Beyond, Excalibur, Kingston, Morrison, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, Roboto.<br/>
		/// Default: true in Beyond, Excalibur, Kingston, Morrison, Roboto.<br/>
		/// </remarks>
		bool ZeroLatency
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HardwareAccelerationResource: 'ResourceRef' in Excalibur, Morrison.<br/>
		/// Flags: LayoutImmutable in Excalibur, Morrison.<br/>
		/// </remarks>
		ResourceRef HardwareAccelerationResource
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InlinedData: 'Vec[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<IVec> InlinedData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
