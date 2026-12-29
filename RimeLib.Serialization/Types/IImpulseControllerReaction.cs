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
	/// ImpulseControllerReaction, declared in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Contact, DAI, Genesis, Jupiter, ValueType in NFS12, Blittable | Homogeneous | ValueType in Roboto.<br/>
	/// </remarks>
	public interface IImpulseControllerReaction
	{
		/// <remarks>
		/// Impulse: 'ImpulseControllerPair' in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// Flags: Blittable in Contact, DAI, Genesis, Jupiter, none in NFS12, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { Min: 0.0, Max: 0.0 } in Contact, DAI, Genesis, Jupiter, NFS12, { Max: 0.0, Min: 0.0 } in Roboto.<br/>
		/// </remarks>
		IImpulseControllerPair Impulse
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DelayTime: 'ImpulseControllerPair' in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// Flags: Blittable in Contact, DAI, Genesis, Jupiter, none in NFS12, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { Min: 0.0, Max: 0.0 } in Contact, DAI, Genesis, Jupiter, NFS12, { Max: 0.0, Min: 0.0 } in Roboto.<br/>
		/// </remarks>
		IImpulseControllerPair DelayTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RampTime: 'ImpulseControllerPair' in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// Flags: Blittable in Contact, DAI, Genesis, Jupiter, none in NFS12, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { Min: 0.0, Max: 0.0 } in Contact, DAI, Genesis, Jupiter, NFS12, { Max: 0.0, Min: 0.0 } in Roboto.<br/>
		/// </remarks>
		IImpulseControllerPair RampTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Duration: 'ImpulseControllerPair' in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// Flags: Blittable in Contact, DAI, Genesis, Jupiter, none in NFS12, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { Min: 0.0, Max: 0.0 } in Contact, DAI, Genesis, Jupiter, NFS12, { Max: 0.0, Min: 0.0 } in Roboto.<br/>
		/// </remarks>
		IImpulseControllerPair Duration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FadeTime: 'ImpulseControllerPair' in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// Flags: Blittable in Contact, DAI, Genesis, Jupiter, none in NFS12, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { Min: 0.0, Max: 0.0 } in Contact, DAI, Genesis, Jupiter, NFS12, { Max: 0.0, Min: 0.0 } in Roboto.<br/>
		/// </remarks>
		IImpulseControllerPair FadeTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Compression: 'ImpulseControllerPair' in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// Flags: Blittable in Contact, DAI, Genesis, Jupiter, none in NFS12, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { Min: 0.0, Max: 0.0 } in Contact, DAI, Genesis, Jupiter, NFS12, { Max: 0.0, Min: 0.0 } in Roboto.<br/>
		/// </remarks>
		IImpulseControllerPair Compression
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Wave: 'ImpulseControllerWavePair' in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// Flags: Blittable in Contact, DAI, Genesis, Jupiter, none in NFS12, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { Min: { Amplitude: 1.0, Base: 0.0, Offset: 0.0, Frequency: 4.0, Function: 0, LPF: -1.0, HPF: 1.0, Invert: false }, Max: { Amplitude: 1.0, Base: 0.0, Offset: 0.0, Frequency: 4.0, Function: 0, LPF: -1.0, HPF: 1.0, Invert: false } } in Contact, DAI, Genesis, Jupiter, NFS12, { Max: { Offset: 0.0, Base: 0.0, Function: 0, LPF: -1.0, Frequency: 4.0, HPF: 1.0, Amplitude: 1.0, Invert: false }, Min: { Offset: 0.0, Base: 0.0, Function: 0, LPF: -1.0, Frequency: 4.0, HPF: 1.0, Amplitude: 1.0, Invert: false } } in Roboto.<br/>
		/// </remarks>
		IImpulseControllerWavePair Wave
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
