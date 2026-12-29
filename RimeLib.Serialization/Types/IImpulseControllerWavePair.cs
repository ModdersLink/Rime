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
	/// ImpulseControllerWavePair, declared in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Contact, DAI, Genesis, Jupiter, ValueType in NFS12, Blittable | Homogeneous | ValueType in Roboto.<br/>
	/// </remarks>
	public interface IImpulseControllerWavePair
	{
		/// <remarks>
		/// Min: 'CinebotWaveformData' in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// Flags: Blittable in Contact, DAI, Genesis, Jupiter, none in NFS12, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { Amplitude: 1.0, Base: 0.0, Offset: 0.0, Frequency: 4.0, Function: 0, LPF: -1.0, HPF: 1.0, Invert: false } in Contact, DAI, Genesis, Jupiter, NFS12, { Offset: 0.0, Base: 0.0, Function: 0, LPF: -1.0, Frequency: 4.0, HPF: 1.0, Amplitude: 1.0, Invert: false } in Roboto.<br/>
		/// </remarks>
		ICinebotWaveformData Min
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Max: 'CinebotWaveformData' in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// Flags: Blittable in Contact, DAI, Genesis, Jupiter, none in NFS12, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { Amplitude: 1.0, Base: 0.0, Offset: 0.0, Frequency: 4.0, Function: 0, LPF: -1.0, HPF: 1.0, Invert: false } in Contact, DAI, Genesis, Jupiter, NFS12, { Offset: 0.0, Base: 0.0, Function: 0, LPF: -1.0, Frequency: 4.0, HPF: 1.0, Amplitude: 1.0, Invert: false } in Roboto.<br/>
		/// </remarks>
		ICinebotWaveformData Max
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
