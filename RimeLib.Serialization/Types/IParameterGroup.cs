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
	/// ParameterGroup, declared in Beyond, Glacier, Kingston, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Glacier, Kingston, Morrison.<br/>
	/// </remarks>
	public interface IParameterGroup :
		IAudioGraphNodePortGroup
	{
		/// <remarks>
		/// Parameter: 'GlobalParameter' in Beyond, Glacier, Kingston, Morrison.<br/>
		/// Flags: none in Beyond, Glacier, Kingston, Morrison.<br/>
		/// Default: { ParameterName: "", DefaultValue: 0.0 } in Beyond, Glacier, Kingston, Morrison.<br/>
		/// </remarks>
		IGlobalParameter Parameter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Out: 'AudioGraphNodePort' in Beyond, Glacier, Kingston, Morrison.<br/>
		/// Flags: Blittable in Beyond, Glacier, Kingston, Morrison.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Glacier, Kingston, Morrison.<br/>
		/// </remarks>
		IAudioGraphNodePort Out
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// In: 'AudioGraphNodePort' in Beyond, Glacier, Kingston, Morrison.<br/>
		/// Flags: Blittable in Beyond, Glacier, Kingston, Morrison.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Glacier, Kingston, Morrison.<br/>
		/// </remarks>
		IAudioGraphNodePort In
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
