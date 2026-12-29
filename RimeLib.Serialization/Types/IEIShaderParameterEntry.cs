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
	/// EIShaderParameterEntry, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier.<br/>
	/// </remarks>
	public interface IEIShaderParameterEntry
	{
		/// <remarks>
		/// Property: 'EIDynamicInterfaceProperty' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Name: "", Realm: 0, Id: 0, TypeHash: 0, GroupIndex: 0 } in Glacier.<br/>
		/// </remarks>
		IEIDynamicInterfaceProperty Property
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParameterKey: 'ParamDbKeySerialized' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { Data: "00000000-0000-0000-0000-000000000000" } in Glacier.<br/>
		/// </remarks>
		IParamDbKeySerialized ParameterKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
