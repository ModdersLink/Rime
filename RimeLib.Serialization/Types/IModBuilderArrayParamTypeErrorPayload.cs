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
	/// ModBuilderArrayParamTypeErrorPayload, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IModBuilderArrayParamTypeErrorPayload :
		IModBuilderFunctionErrorPayload
	{
		/// <remarks>
		/// errorInfo: 'ModBuilderArrayParamTypeErrorInfo' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Kingston.<br/>
		/// Default: { ProvidedType: 0, ArrayIndex: 4294967295, ExpectedType: 0 } in Glacier, Kingston.<br/>
		/// </remarks>
		IModBuilderArrayParamTypeErrorInfo errorInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
