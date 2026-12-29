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
	/// SampleAndForgetNodeData, declared in Genesis, Havana, Jupiter, NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Havana, Jupiter, NFS12.<br/>
	/// </remarks>
	public interface ISampleAndForgetNodeData :
		IAudioGraphNodeData
	{
		/// <remarks>
		/// Frames: 'AudioGraphNodePort' in Genesis, Havana, Jupiter, NFS12.<br/>
		/// Flags: Blittable in Genesis, Havana, Jupiter, none in NFS12.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Genesis, Havana, Jupiter, NFS12.<br/>
		/// </remarks>
		IAudioGraphNodePort Frames
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Output: 'SampleAndForgetEntry[]' in Genesis, Havana, Jupiter, NFS12.<br/>
		/// Flags: none in Genesis, Havana, Jupiter, NFS12.<br/>
		/// </remarks>
		IList<ISampleAndForgetEntry?> Output
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
