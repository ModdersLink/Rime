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
	/// ListenerAreaTypeNodeData, declared in Casablanca, Glacier, Incom, Kingston, PVZGW3, Pamplona, Tunguska, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Incom, Kingston, PVZGW3, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IListenerAreaTypeNodeData :
		IAudioGraphNodeData
	{
		/// <remarks>
		/// AreaType: 'AudioGraphNodePort' in Casablanca, Glacier, Incom, Kingston, PVZGW3, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, PVZGW3, Walrus, Blittable in Glacier, Kingston, Pamplona, Tunguska, Whiteshark.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Casablanca, Glacier, Incom, Kingston, PVZGW3, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IAudioGraphNodePort AreaType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsInterior: 'AudioGraphNodePort' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Glacier, Kingston.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		IAudioGraphNodePort IsInterior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxInteriorProximity: 'AudioGraphNodePort' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Glacier, Kingston.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		IAudioGraphNodePort MaxInteriorProximity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ListenerId: 'Int32' in Casablanca, Glacier, Incom, Kingston, PVZGW3, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, PVZGW3, Pamplona, Tunguska, Walrus, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0 in Casablanca, Glacier, Incom, Kingston, PVZGW3, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		int ListenerId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseDefaultListener: 'Boolean' in Casablanca, Glacier, Incom, Kingston, PVZGW3, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, PVZGW3, Pamplona, Tunguska, Walrus, Whiteshark, Blittable in Glacier.<br/>
		/// Default: true in Casablanca, Glacier, Incom, Kingston, PVZGW3, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool UseDefaultListener
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
