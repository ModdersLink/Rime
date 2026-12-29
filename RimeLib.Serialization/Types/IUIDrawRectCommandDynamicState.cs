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
	/// UIDrawRectCommandDynamicState, declared in Beyond, Excalibur, FC25, FC26, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Excalibur, FC25, FC26, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
	/// </remarks>
	public interface IUIDrawRectCommandDynamicState
	{
		/// <summary>
		/// The type of UIDrawRectCommandDynamicState.ShaderProgram, which differs between games.
		/// </summary>
		/// <remarks>
		/// ShaderProgram: 'ShaderProgram' from Beyond, Excalibur, FC25, FC26, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// int: 'Int32' from Incom, Walrus.<br/>
		/// </remarks>
		public union ShaderProgramUnion(ShaderProgram, int);

		/// <remarks>
		/// NonPremultipliedColor: 'Vec4' in Beyond, Excalibur, FC25, FC26, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Excalibur, FC25, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in FC26.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 } in Beyond, Excalibur, FC25, FC26, Incom, Morrison, PVZGW3, Roboto, Talladega, Walrus, { X: 1.0, Y: 1.0, Z: 1.0, w: 1.0 } in Kingston.<br/>
		/// </remarks>
		IVec4 NonPremultipliedColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Rect: 'Vec4' in Beyond, Excalibur, FC25, FC26, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Excalibur, FC25, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in FC26.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 } in Beyond, Excalibur, FC25, FC26, Incom, Morrison, PVZGW3, Roboto, Talladega, Walrus, { X: 0.0, Y: 0.0, Z: 0.0, w: 0.0 } in Kingston.<br/>
		/// </remarks>
		IVec4 Rect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UvRect: 'Vec4' in Beyond, Excalibur, FC25, FC26, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Excalibur, FC25, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in FC26.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 } in Beyond, Excalibur, FC25, FC26, Incom, Morrison, PVZGW3, Roboto, Talladega, Walrus, { X: 0.0, Y: 0.0, Z: 0.0, w: 0.0 } in Kingston.<br/>
		/// </remarks>
		IVec4 UvRect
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
		/// FieldFlagTeleported0: 'UInt8' in Beyond, Excalibur, FC25, FC26, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Morrison, PVZGW3, Roboto, Talladega, Blittable in FC26.<br/>
		/// Default: 0 in Beyond, Excalibur, FC25, FC26, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		byte FieldFlagTeleported0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Texture: 'TextureResourceHandle' in Beyond, Excalibur, FC25, FC26, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Excalibur, FC25, FC26, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		ITextureResourceHandle Texture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
