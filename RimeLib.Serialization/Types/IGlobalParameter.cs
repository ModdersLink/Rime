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
	/// GlobalParameter, declared in Beyond, Glacier, Kingston, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Glacier, Kingston, Morrison.<br/>
	/// </remarks>
	public interface IGlobalParameter
	{
		/// <remarks>
		/// ParameterName: 'CString' in Beyond, Glacier, Kingston, Morrison.<br/>
		/// Flags: LayoutImmutable in Beyond, Kingston, Morrison, none in Glacier.<br/>
		/// Default: "" in Beyond, Glacier, Kingston, Morrison.<br/>
		/// </remarks>
		string ParameterName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultValue: 'Float32' in Beyond, Glacier, Kingston, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Kingston, Morrison, Blittable in Glacier.<br/>
		/// Default: 0.0 in Beyond, Glacier, Kingston, Morrison.<br/>
		/// </remarks>
		float DefaultValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
