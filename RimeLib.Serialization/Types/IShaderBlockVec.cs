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
	/// ShaderBlockVec, declared in Beyond, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
	/// </remarks>
	public interface IShaderBlockVec
	{
		/// <summary>
		/// The type of ShaderBlockVec.Name, which differs between games.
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
		/// Values: 'Vec4[]' in Beyond, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		IList<IVec4> Values
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Value: 'Vec4' in Excalibur.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 } in Excalibur.<br/>
		/// </remarks>
		IVec4 Value
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
