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
	/// ConfigurableRangeMapperEntry, declared in Beyond, Casablanca, Contact, DAI, Glacier, Incom, Kingston, Morrison, Pamplona, Tunguska, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, DAI, Glacier, Incom, Kingston, Morrison, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IConfigurableRangeMapperEntry :
		IAudioGraphNodePortGroup
	{
		/// <remarks>
		/// OutputValue: 'AudioGraphNodePort' in Beyond, Casablanca, Contact, DAI, Glacier, Incom, Kingston, Morrison, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable in Beyond, Contact, DAI, Glacier, Kingston, Morrison, Pamplona, Tunguska, Whiteshark, Blittable | Homogeneous in Casablanca, Incom, Walrus.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Casablanca, Contact, DAI, Glacier, Incom, Kingston, Morrison, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IAudioGraphNodePort OutputValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RangeStart: 'AudioGraphNodePort' in Beyond, Casablanca, Contact, DAI, Glacier, Incom, Kingston, Morrison, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable in Beyond, Contact, DAI, Glacier, Kingston, Morrison, Pamplona, Tunguska, Whiteshark, Blittable | Homogeneous in Casablanca, Incom, Walrus.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Casablanca, Contact, DAI, Glacier, Incom, Kingston, Morrison, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IAudioGraphNodePort RangeStart
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RangeEnd: 'AudioGraphNodePort' in Beyond, Casablanca, Contact, DAI, Glacier, Incom, Kingston, Morrison, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable in Beyond, Contact, DAI, Glacier, Kingston, Morrison, Pamplona, Tunguska, Whiteshark, Blittable | Homogeneous in Casablanca, Incom, Walrus.<br/>
		/// Default: { UnconnectedValue: -1.0, ValueIndex: 0, IsConnected: false } in Beyond, Glacier, Kingston, Morrison, { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Casablanca, Contact, DAI, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IAudioGraphNodePort RangeEnd
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
