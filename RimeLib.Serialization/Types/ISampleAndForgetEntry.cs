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
	/// SampleAndForgetEntry, declared in Genesis, Havana, Jupiter, NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Havana, Jupiter, NFS12.<br/>
	/// </remarks>
	public interface ISampleAndForgetEntry :
		IAudioGraphNodePortGroup
	{
		/// <remarks>
		/// Sample: 'AudioGraphNodePort' in Genesis, Havana, Jupiter, NFS12.<br/>
		/// Flags: Blittable in Genesis, Havana, Jupiter, none in NFS12.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Genesis, Havana, Jupiter, NFS12.<br/>
		/// </remarks>
		IAudioGraphNodePort Sample
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// In: 'AudioGraphNodePort' in Genesis, Havana, Jupiter, NFS12.<br/>
		/// Flags: Blittable in Genesis, Havana, Jupiter, none in NFS12.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Genesis, Havana, Jupiter, NFS12.<br/>
		/// </remarks>
		IAudioGraphNodePort In
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Default: 'AudioGraphNodePort' in Genesis, Havana, Jupiter, NFS12.<br/>
		/// Flags: Blittable in Genesis, Havana, Jupiter, none in NFS12.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Genesis, Havana, Jupiter, NFS12.<br/>
		/// </remarks>
		IAudioGraphNodePort Default
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Out: 'AudioGraphNodePort' in Genesis, Havana, Jupiter, NFS12.<br/>
		/// Flags: Blittable in Genesis, Havana, Jupiter, none in NFS12.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Genesis, Havana, Jupiter, NFS12.<br/>
		/// </remarks>
		IAudioGraphNodePort Out
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
