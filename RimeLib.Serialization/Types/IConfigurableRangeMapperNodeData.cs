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
	/// ConfigurableRangeMapperNodeData, declared in Beyond, Casablanca, Contact, DAI, Glacier, Incom, Kingston, Morrison, Pamplona, Tunguska, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, DAI, Glacier, Incom, Kingston, Morrison, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IConfigurableRangeMapperNodeData :
		IAudioGraphNodeData
	{
		/// <remarks>
		/// Ranges: 'ConfigurableRangeMapperEntry[]' in Beyond, Casablanca, Contact, DAI, Glacier, Incom, Kingston, Morrison, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, DAI, Glacier, Incom, Kingston, Morrison, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IList<IConfigurableRangeMapperEntry?> Ranges
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputValue: 'AudioGraphNodePort' in Beyond, Casablanca, Contact, DAI, Glacier, Incom, Kingston, Morrison, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable in Beyond, Contact, DAI, Glacier, Kingston, Morrison, Pamplona, Tunguska, Whiteshark, Blittable | Homogeneous in Casablanca, Incom, Walrus.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Casablanca, Contact, DAI, Glacier, Incom, Kingston, Morrison, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IAudioGraphNodePort InputValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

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
		/// DefaultOutputValue: 'AudioGraphNodePort' in Beyond, Casablanca, Contact, DAI, Glacier, Incom, Kingston, Morrison, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable in Beyond, Contact, DAI, Glacier, Kingston, Morrison, Pamplona, Tunguska, Whiteshark, Blittable | Homogeneous in Casablanca, Incom, Walrus.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Casablanca, Contact, DAI, Glacier, Incom, Kingston, Morrison, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IAudioGraphNodePort DefaultOutputValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultOutputValueEnabled: 'Boolean' in Beyond, Casablanca, Contact, DAI, Glacier, Incom, Kingston, Morrison, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Incom, Kingston, Morrison, Pamplona, Tunguska, Walrus, Whiteshark, Blittable in Glacier.<br/>
		/// Default: true in Beyond, Casablanca, Contact, DAI, Glacier, Incom, Kingston, Morrison, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool DefaultOutputValueEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
