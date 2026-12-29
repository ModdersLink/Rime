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
	/// ModBuilderVariableIndexOobErrorPayload, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IModBuilderVariableIndexOobErrorPayload :
		IModBuilderFunctionErrorPayload
	{
		/// <remarks>
		/// errorInfo: 'ModBuilderVariableIndexOobErrorInfo' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Kingston.<br/>
		/// Default: { ObjectIndex: 4294967295, VariableIndex: 4294967295, VariableCount: 0, ObjectType: 4294967295 } in Glacier, { VariableIndex: 4294967295, VariableCount: 0, ObjectType: 4294967295, ObjectIndex: 4294967295 } in Kingston.<br/>
		/// </remarks>
		IModBuilderVariableIndexOobErrorInfo errorInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
