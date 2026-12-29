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
	/// ModBuilderVariableOverLimitErrorPayload, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IModBuilderVariableOverLimitErrorPayload :
		IModBuilderErrorPayloadBase
	{
		/// <remarks>
		/// errorInfo: 'ModBuilderVariableOverLimitErrorInfo' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Kingston.<br/>
		/// Default: { NumberLimit: 0, ObjectType: 4294967295, ProvidedNumber: 0 } in Glacier, Kingston.<br/>
		/// </remarks>
		IModBuilderVariableOverLimitErrorInfo errorInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
