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
	/// LiveReverbMetricsEnvironmentNodeData, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// </remarks>
	public interface ILiveReverbMetricsEnvironmentNodeData :
		IAudioGraphNodeData
	{
		/// <remarks>
		/// EnvironmentOpenness: 'AudioGraphNodePort' in Beyond, Morrison.<br/>
		/// Flags: Blittable in Beyond, Morrison.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Morrison.<br/>
		/// </remarks>
		IAudioGraphNodePort EnvironmentOpenness
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
