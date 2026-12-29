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
	/// ParamRouterNodeData, declared in Havana, NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana, NFS12.<br/>
	/// </remarks>
	public interface IParamRouterNodeData :
		IAudioGraphNodeData
	{
		/// <remarks>
		/// RouteIn: 'AudioGraphNodePort' in Havana, NFS12.<br/>
		/// Flags: Blittable in Havana, none in NFS12.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Havana, NFS12.<br/>
		/// </remarks>
		IAudioGraphNodePort RouteIn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RouteOut: 'AudioGraphNodePort' in Havana, NFS12.<br/>
		/// Flags: Blittable in Havana, none in NFS12.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Havana, NFS12.<br/>
		/// </remarks>
		IAudioGraphNodePort RouteOut
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultOut: 'AudioGraphNodePort' in Havana, NFS12.<br/>
		/// Flags: Blittable in Havana, none in NFS12.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Havana, NFS12.<br/>
		/// </remarks>
		IAudioGraphNodePort DefaultOut
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IO: 'ParamRouterEntry[]' in Havana, NFS12.<br/>
		/// Flags: none in Havana, NFS12.<br/>
		/// </remarks>
		IList<IParamRouterEntry?> IO
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
