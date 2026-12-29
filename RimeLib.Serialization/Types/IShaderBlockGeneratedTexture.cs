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
	/// ShaderBlockGeneratedTexture, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega, Blittable | Homogeneous | ValueType in Roboto.<br/>
	/// </remarks>
	public interface IShaderBlockGeneratedTexture
	{
		/// <summary>
		/// The type of ShaderBlockGeneratedTexture.Name, which differs between games.
		/// </summary>
		/// <remarks>
		/// IParamDbKeyData: 'ParamDbKeyData' from Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// uint: 'UInt32' from Roboto.<br/>
		/// </remarks>
		public union NameUnion(IParamDbKeyData, uint);

		/// <remarks>
		/// Name: 'ParamDbKeyData' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega, 'UInt32' in Roboto.<br/>
		/// Flags: Blittable in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega, Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: { Data: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 } } in Beyond, Excalibur, Morrison, Talladega, { Data: null } in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, 0 in Roboto.<br/>
		/// </remarks>
		NameUnion Name
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Value: 'Int32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		int Value
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
