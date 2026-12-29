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
	/// UIDrawDistanceFieldCommandStaticState, declared in Beyond, Excalibur, FC25, FC26, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Beyond, Excalibur, FC25, FC26, Kingston, Morrison, Talladega, Blittable | Homogeneous | ValueType in Incom, PVZGW3, Roboto, Walrus.<br/>
	/// </remarks>
	public interface IUIDrawDistanceFieldCommandStaticState
	{
		/// <summary>
		/// The type of UIDrawDistanceFieldCommandStaticState.ShaderProgram, which differs between games.
		/// </summary>
		/// <remarks>
		/// ShaderProgram: 'ShaderProgram' from Beyond, Excalibur, FC25, FC26, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// int: 'Int32' from Incom, Walrus.<br/>
		/// </remarks>
		public union ShaderProgramUnion(ShaderProgram, int);

		/// <remarks>
		/// Params: 'UIElementBitmapDistanceFieldParams' in Beyond, Excalibur, FC25, FC26, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable in Beyond, Excalibur, FC25, FC26, Kingston, Morrison, Talladega, Blittable | Homogeneous in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Default: { OutlineColor: { Rgb: { x: 0.0, y: 0.0, z: 1.0 }, Alpha: 1.0 }, OutlineOuter: 0.0, AlphaThreshold: 0.496, DistanceScale: 5.0, OutlineInner: 0.0 } in Beyond, Talladega, { OutlineColor: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 }, OutlineOuter: 0.0, AlphaThreshold: 0.496, DistanceScale: 5.0, OutlineInner: 0.0 } in Excalibur, FC26, { OutlineColor: { Rgb: { x: 0.0, y: 0.0, z: 0.0 }, Alpha: 0.0 }, OutlineOuter: 0.0, AlphaThreshold: 0.0, DistanceScale: 0.0, OutlineInner: 0.0 } in FC25, { OutlineColor: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 }, AlphaThreshold: 0.496, DistanceScale: 5.0, OutlineInner: 0.0, OutlineOuter: 0.0 } in Incom, PVZGW3, Walrus, { OutlineColor: { Rgb: { X: 1.0, Y: 1.0, Z: 1.0 }, Alpha: 1.0 }, OutlineOuter: 0.0, AlphaThreshold: 0.496, DistanceScale: 5.0, OutlineInner: 0.0 } in Kingston, { OutlineColor: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 }, OutlineOuter: 0.0, DistanceScale: 5.0, OutlineInner: 0.0, AlphaThreshold: 0.496 } in Morrison, { OutlineColor: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 }, OutlineInner: 0.0, DistanceScale: 5.0, OutlineOuter: 0.0, AlphaThreshold: 0.496 } in Roboto.<br/>
		/// </remarks>
		IUIElementBitmapDistanceFieldParams Params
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
	}
}
