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
	/// ParamRouterEntry, declared in Havana, NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana, NFS12.<br/>
	/// </remarks>
	public interface IParamRouterEntry :
		IAudioGraphNodePortGroup
	{
		/// <remarks>
		/// In: 'AudioGraphNodePort' in Havana, NFS12.<br/>
		/// Flags: Blittable in Havana, none in NFS12.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Havana, NFS12.<br/>
		/// </remarks>
		IAudioGraphNodePort In
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Out: 'AudioGraphNodePort' in Havana, NFS12.<br/>
		/// Flags: Blittable in Havana, none in NFS12.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Havana, NFS12.<br/>
		/// </remarks>
		IAudioGraphNodePort Out
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
