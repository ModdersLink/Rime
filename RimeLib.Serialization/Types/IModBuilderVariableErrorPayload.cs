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
	/// ModBuilderVariableErrorPayload, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IModBuilderVariableErrorPayload :
		IModBuilderFunctionErrorPayload
	{
		/// <remarks>
		/// errorInfo: 'ModBuilderVariableErrorInfo' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Kingston.<br/>
		/// Default: { VariableIndex: 4294967295, ObjectType: 4294967295, ObjectIndex: 4294967295 } in Glacier, Kingston.<br/>
		/// </remarks>
		IModBuilderVariableErrorInfo errorInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
