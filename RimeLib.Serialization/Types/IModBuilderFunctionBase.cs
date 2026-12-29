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
	/// ModBuilderFunctionBase, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IModBuilderFunctionBase :
		IModBuilderPackedEnumValue,
		IModBuilderEnumValue
	{
		/// <remarks>
		/// overloads: 'ModBuilderFunctionOverloadBase[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IModBuilderFunctionOverloadBase?> overloads
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
