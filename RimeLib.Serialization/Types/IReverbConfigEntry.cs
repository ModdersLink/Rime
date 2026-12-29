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
	/// ReverbConfigEntry, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// </remarks>
	public interface IReverbConfigEntry :
		IAudioGraphNodePortGroup
	{
		/// <remarks>
		/// ReverbConfig: 'AudioGraphNodePort' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in NFS12.<br/>
		/// </remarks>
		IAudioGraphNodePort ReverbConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Amplitude: 'AudioGraphNodePort' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in NFS12.<br/>
		/// </remarks>
		IAudioGraphNodePort Amplitude
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
