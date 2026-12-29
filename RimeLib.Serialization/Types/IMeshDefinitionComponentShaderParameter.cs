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
	/// MeshDefinitionComponentShaderParameter, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IMeshDefinitionComponentShaderParameter :
		IDataContainer
	{
		/// <remarks>
		/// DefaultValue: 'BoxedValueRef' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		BoxedValueRef DefaultValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeshSlot: 'MeshSlotCategory' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IMeshSlotCategory? MeshSlot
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
