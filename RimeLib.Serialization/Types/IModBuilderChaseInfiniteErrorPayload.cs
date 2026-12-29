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
	/// ModBuilderChaseInfiniteErrorPayload, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IModBuilderChaseInfiniteErrorPayload :
		IModBuilderFunctionErrorPayload
	{
		/// <remarks>
		/// errorInfo: 'ModBuilderChaseInfiniteErrorInfo' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Kingston.<br/>
		/// Default: { Current: 0.0, VariableIndex: 4294967295, ObjectIndex: 4294967295, ObjectType: 4294967295, Target: 0.0, Rate: 0.0 } in Glacier, { VariableIndex: 4294967295, ObjectIndex: 4294967295, Rate: 0.0, Current: 0.0, Target: 0.0, ObjectType: 4294967295 } in Kingston.<br/>
		/// </remarks>
		IModBuilderChaseInfiniteErrorInfo errorInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
