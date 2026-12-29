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
	/// ModBuilderFunctionOverloadBase, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IModBuilderFunctionOverloadBase :
		IDataContainer
	{
		/// <remarks>
		/// Params: 'ModBuilderTypeCheckBase[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IModBuilderTypeCheckBase?> Params
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Deprecated: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// </remarks>
		bool Deprecated
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
