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
	/// ModBuilderFunctionSignatureErrorPayload, declared in Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Kingston.<br/>
	/// </remarks>
	public interface IModBuilderFunctionSignatureErrorPayload :
		IModBuilderFunctionErrorPayload
	{
		/// <remarks>
		/// errorInfo: 'ModBuilderFunctionSignatureErrorInfo' in Kingston.<br/>
		/// Flags: Blittable in Kingston.<br/>
		/// Default: { signatureIndex: 0 } in Kingston.<br/>
		/// </remarks>
		IModBuilderFunctionSignatureErrorInfo errorInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
