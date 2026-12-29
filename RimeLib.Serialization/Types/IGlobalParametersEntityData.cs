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
	/// GlobalParametersEntityData, declared in Beyond, Glacier, Kingston, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Glacier, Kingston, Morrison.<br/>
	/// </remarks>
	public interface IGlobalParametersEntityData :
		IEntityData
	{
		/// <remarks>
		/// ParameterList: 'GlobalParameterList' in Beyond, Glacier, Kingston, Morrison.<br/>
		/// Flags: none in Beyond, Glacier, Kingston, Morrison.<br/>
		/// </remarks>
		IGlobalParameterList? ParameterList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DummyFloat: 'Float32' in Beyond, Glacier, Kingston, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Kingston, Morrison, Blittable in Glacier.<br/>
		/// Default: 0.0 in Beyond, Glacier, Kingston, Morrison.<br/>
		/// </remarks>
		float DummyFloat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
