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
	/// ModBuilderFunctionFloatLimitErrorPayload, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IModBuilderFunctionFloatLimitErrorPayload :
		IModBuilderFunctionErrorPayload
	{
		/// <remarks>
		/// errorInfo: 'ModBuilderFloatLimitErrorInfo' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Kingston.<br/>
		/// Default: { NumberLimit: 0.0, ProvidedNumber: 0.0 } in Glacier, { ProvidedNumber: 0.0, NumberLimit: 0.0 } in Kingston.<br/>
		/// </remarks>
		IModBuilderFloatLimitErrorInfo errorInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
