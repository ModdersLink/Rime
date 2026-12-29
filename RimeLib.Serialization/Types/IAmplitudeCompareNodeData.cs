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
	/// AmplitudeCompareNodeData, declared in Excalibur, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Morrison.<br/>
	/// </remarks>
	public interface IAmplitudeCompareNodeData :
		IAudioGraphNodeData
	{
		/// <remarks>
		/// IsSimilar: 'AudioGraphNodePort' in Excalibur, Morrison.<br/>
		/// Flags: Blittable in Excalibur, Morrison.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Excalibur, Morrison.<br/>
		/// </remarks>
		IAudioGraphNodePort IsSimilar
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Amplitude0Passthrough: 'AudioGraphNodePort' in Excalibur, Morrison.<br/>
		/// Flags: Blittable in Excalibur, Morrison.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Excalibur, Morrison.<br/>
		/// </remarks>
		IAudioGraphNodePort Amplitude0Passthrough
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Amplitude0: 'AudioGraphNodePort' in Excalibur, Morrison.<br/>
		/// Flags: Blittable in Excalibur, Morrison.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Excalibur, Morrison.<br/>
		/// </remarks>
		IAudioGraphNodePort Amplitude0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Amplitude1: 'AudioGraphNodePort' in Excalibur, Morrison.<br/>
		/// Flags: Blittable in Excalibur, Morrison.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Excalibur, Morrison.<br/>
		/// </remarks>
		IAudioGraphNodePort Amplitude1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GainTolerance: 'Float32' in Excalibur, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Morrison.<br/>
		/// Default: 0.1 in Excalibur, Morrison.<br/>
		/// </remarks>
		float GainTolerance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AssertIfDissimilar: 'Boolean' in Excalibur, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Morrison.<br/>
		/// Default: true in Excalibur, Morrison.<br/>
		/// </remarks>
		bool AssertIfDissimilar
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
