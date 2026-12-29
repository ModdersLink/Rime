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
	/// LastEventNodeData, declared in Genesis, Havana, Jupiter, NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Havana, Jupiter, NFS12.<br/>
	/// </remarks>
	public interface ILastEventNodeData :
		IAudioGraphNodeData
	{
		/// <remarks>
		/// Pause: 'AudioGraphNodePort' in Genesis, Havana, Jupiter, NFS12.<br/>
		/// Flags: Blittable in Genesis, Havana, Jupiter, none in NFS12.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Genesis, Havana, Jupiter, NFS12.<br/>
		/// </remarks>
		IAudioGraphNodePort Pause
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Resume: 'AudioGraphNodePort' in Genesis, Havana, Jupiter, NFS12.<br/>
		/// Flags: Blittable in Genesis, Havana, Jupiter, none in NFS12.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Genesis, Havana, Jupiter, NFS12.<br/>
		/// </remarks>
		IAudioGraphNodePort Resume
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Entries: 'LastEventEntry[]' in Genesis, Havana, Jupiter, NFS12.<br/>
		/// Flags: none in Genesis, Havana, Jupiter, NFS12.<br/>
		/// </remarks>
		IList<ILastEventEntry?> Entries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PauseOnCreation: 'Boolean' in Genesis, Havana, Jupiter, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Havana, Jupiter, NFS12.<br/>
		/// Default: false in Genesis, Havana, Jupiter, NFS12.<br/>
		/// </remarks>
		bool PauseOnCreation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RecordWhileOpen: 'Boolean' in Genesis, Havana, Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Havana, Jupiter.<br/>
		/// Default: true in Genesis, Havana, Jupiter.<br/>
		/// </remarks>
		bool RecordWhileOpen
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
