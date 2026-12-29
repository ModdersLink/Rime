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
	/// UIDrawTextCommandStaticState, declared in Beyond, Excalibur, FC25, FC26, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Excalibur, FC25, FC26, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
	/// </remarks>
	public interface IUIDrawTextCommandStaticState
	{
		/// <summary>
		/// The type of UIDrawTextCommandStaticState.ShaderProgram, which differs between games.
		/// </summary>
		/// <remarks>
		/// ShaderProgram: 'ShaderProgram' from Beyond, Excalibur, FC25, FC26, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// int: 'Int32' from Incom, Walrus.<br/>
		/// </remarks>
		public union ShaderProgramUnion(ShaderProgram, int);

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
		/// MeasureOnlyVisibleGlyphs: 'Boolean' in Beyond, Excalibur, FC25, FC26, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in FC26.<br/>
		/// Default: false in Beyond, Excalibur, FC25, FC26, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		bool MeasureOnlyVisibleGlyphs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeasureHandle: 'UIImReverseHandle' in Beyond, Excalibur, FC25, FC26, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Excalibur, FC25, FC26, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		IUIImReverseHandle MeasureHandle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Config: 'UIImTextCommandConfig' in Incom, Walrus.<br/>
		/// Flags: none in Incom, Walrus.<br/>
		/// Default: { Effect: null, Style: null, HorizontalAlignment: 0, VerticalAlignment: 2, Scale: 1.0, Offset: 0.0, ClipToRect: false, Wordwrap: false, PasswordMode: false, Scrollable: false } in Incom, Walrus.<br/>
		/// </remarks>
		IUIImTextCommandConfig Config
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
