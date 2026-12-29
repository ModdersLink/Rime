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
	/// UIDrawAdvancedRectCommandStaticState, declared in Beyond, Excalibur, FC25, FC26, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Beyond, Excalibur, FC25, FC26, Kingston, Morrison, Talladega, Blittable | Homogeneous | ValueType in Incom, PVZGW3, Roboto, Walrus.<br/>
	/// </remarks>
	public interface IUIDrawAdvancedRectCommandStaticState
	{
		/// <summary>
		/// The type of UIDrawAdvancedRectCommandStaticState.ShaderProgram, which differs between games.
		/// </summary>
		/// <remarks>
		/// ShaderProgram: 'ShaderProgram' from Beyond, Excalibur, FC25, FC26, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// int: 'Int32' from Incom, Walrus.<br/>
		/// </remarks>
		public union ShaderProgramUnion(ShaderProgram, int);

		/// <remarks>
		/// AddressU: 'TextureAddress' in Beyond, Excalibur, FC25, FC26, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in FC26.<br/>
		/// Default: 2 in Beyond, Excalibur, FC25, FC26, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		TextureAddress AddressU
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShaderProgram: 'ShaderProgram' in Beyond, Excalibur, FC25, FC26, Kingston, Morrison, PVZGW3, Roboto, Talladega, 'Int32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in FC26.<br/>
		/// Default: 2020674742 in Beyond, Excalibur, FC25, FC26, Kingston, Morrison, Talladega, 0 in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		ShaderProgramUnion ShaderProgram
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AddressV: 'TextureAddress' in Beyond, Excalibur, FC25, FC26, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in FC26.<br/>
		/// Default: 2 in Beyond, Excalibur, FC25, FC26, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		TextureAddress AddressV
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt8' in Beyond, Excalibur, FC25, FC26, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in FC26.<br/>
		/// Default: 0 in Beyond, Excalibur, FC25, FC26, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		byte FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Outlined: 'Boolean' in Beyond, Excalibur, FC25, FC26, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in FC26.<br/>
		/// Default: false in Beyond, Excalibur, FC25, FC26, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		bool Outlined
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Filled: 'Boolean' in Beyond, Excalibur, FC25, FC26, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in FC26.<br/>
		/// Default: false in Beyond, Excalibur, FC25, FC26, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		bool Filled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Gradient: 'Boolean' in Beyond, Excalibur, FC25, FC26, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in FC26.<br/>
		/// Default: false in Beyond, Excalibur, FC25, FC26, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		bool Gradient
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
