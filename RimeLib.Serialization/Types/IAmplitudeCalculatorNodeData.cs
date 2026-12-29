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
	/// AmplitudeCalculatorNodeData, declared in Excalibur, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Morrison.<br/>
	/// </remarks>
	public interface IAmplitudeCalculatorNodeData :
		IAudioGraphNodeData
	{
		/// <remarks>
		/// Amplitudes: 'AmplitudeEntry[]' in Excalibur, Morrison.<br/>
		/// Flags: none in Excalibur, Morrison.<br/>
		/// </remarks>
		IList<IAmplitudeEntry?> Amplitudes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Gains: 'GainEntry[]' in Excalibur, Morrison.<br/>
		/// Flags: none in Excalibur, Morrison.<br/>
		/// </remarks>
		IList<IGainEntry?> Gains
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OriginalForComparisonDebug: 'AudioGraphNodePort' in Excalibur, Morrison.<br/>
		/// Flags: Blittable in Excalibur, Morrison.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Excalibur, Morrison.<br/>
		/// </remarks>
		IAudioGraphNodePort OriginalForComparisonDebug
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FinalAmplitude: 'AudioGraphNodePort' in Excalibur, Morrison.<br/>
		/// Flags: Blittable in Excalibur, Morrison.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Excalibur, Morrison.<br/>
		/// </remarks>
		IAudioGraphNodePort FinalAmplitude
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
