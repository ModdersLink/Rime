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
	/// ShaderBlockConditional, declared in Beyond, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Beyond, Excalibur, Kingston, Morrison, Talladega, Blittable | Homogeneous | ValueType in Incom, PVZGW3, Roboto, Walrus.<br/>
	/// </remarks>
	public interface IShaderBlockConditional
	{
		/// <summary>
		/// The type of ShaderBlockConditional.Name, which differs between games.
		/// </summary>
		/// <remarks>
		/// IParamDbKeyData: 'ParamDbKeyData' from Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// uint: 'UInt32' from Incom, PVZGW3, Roboto.<br/>
		/// IShaderBlockParameter: 'ShaderBlockParameter' from Walrus.<br/>
		/// </remarks>
		public union NameUnion(IParamDbKeyData, uint, IShaderBlockParameter);

		/// <remarks>
		/// Name: 'ParamDbKeyData' in Beyond, Excalibur, Kingston, Morrison, Talladega, 'UInt32' in Incom, PVZGW3, Roboto, 'ShaderBlockParameter' in Walrus.<br/>
		/// Flags: Blittable in Beyond, Excalibur, Kingston, Morrison, Talladega, Blittable | LayoutImmutable in Incom, PVZGW3, Roboto, Blittable | Homogeneous in Walrus.<br/>
		/// Default: { Data: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 } } in Beyond, Excalibur, Morrison, Talladega, 0 in Incom, PVZGW3, Roboto, { Data: { X: 0.0, Y: 0.0, Z: 0.0, w: 0.0 } } in Kingston, { Part0: 0, Part1: 0 } in Walrus.<br/>
		/// </remarks>
		NameUnion Name
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Value: 'UInt8' in Beyond, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Default: 0 in Beyond, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		byte Value
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
