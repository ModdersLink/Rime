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
	/// ShaderParameter, declared in Casablanca, DAI, Excalibur, Genesis, Morrison, PVZGW2, Pamplona, Roboto, Tunguska, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, DAI, Genesis, Morrison, PVZGW2, Pamplona, Tunguska, Whiteshark, Blittable | ValueType in Excalibur, Blittable | Homogeneous | ValueType in Roboto.<br/>
	/// </remarks>
	public interface IShaderParameter :
		IDataContainer,
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// ParameterName: 'CString' in Casablanca, DAI, Genesis, Morrison, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Casablanca, DAI, Genesis, Morrison, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// Default: "" in Casablanca, DAI, Genesis, Morrison, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// </remarks>
		string ParameterName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShaderParameterHandle: 'ParamDbKeySerialized' in Excalibur.<br/>
		/// Flags: Blittable in Excalibur.<br/>
		/// Default: { Data: "00000000-0000-0000-0000-000000000000" } in Excalibur.<br/>
		/// </remarks>
		IParamDbKeySerialized ShaderParameterHandle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParameterNameHash: 'UInt32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		uint ParameterNameHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Handle: 'UInt32' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: 0 in Roboto.<br/>
		/// </remarks>
		uint Handle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
