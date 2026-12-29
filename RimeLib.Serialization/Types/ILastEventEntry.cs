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
	/// LastEventEntry, declared in Genesis, Havana, Jupiter, NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Havana, Jupiter, NFS12.<br/>
	/// </remarks>
	public interface ILastEventEntry :
		IAudioGraphNodePortGroup
	{
		/// <remarks>
		/// Input: 'AudioGraphNodePort' in Genesis, Havana, Jupiter, NFS12.<br/>
		/// Flags: Blittable in Genesis, Havana, Jupiter, none in NFS12.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Genesis, Havana, Jupiter, NFS12.<br/>
		/// </remarks>
		IAudioGraphNodePort Input
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Output: 'AudioGraphNodePort' in Genesis, Havana, Jupiter, NFS12.<br/>
		/// Flags: Blittable in Genesis, Havana, Jupiter, none in NFS12.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Genesis, Havana, Jupiter, NFS12.<br/>
		/// </remarks>
		IAudioGraphNodePort Output
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StoreEvent: 'Boolean' in Genesis, Havana, Jupiter, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Havana, Jupiter, NFS12.<br/>
		/// Default: true in Genesis, Havana, Jupiter, NFS12.<br/>
		/// </remarks>
		bool StoreEvent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
