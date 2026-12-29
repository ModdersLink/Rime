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
	/// MultiTapParamDelayGroup, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// </remarks>
	public interface IMultiTapParamDelayGroup :
		IAudioGraphNodePortGroup
	{
		/// <remarks>
		/// DelayIndex: 'AudioGraphNodePort' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in NFS12.<br/>
		/// </remarks>
		IAudioGraphNodePort DelayIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tap: 'AudioGraphNodePort' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in NFS12.<br/>
		/// </remarks>
		IAudioGraphNodePort Tap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
