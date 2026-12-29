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
	/// RimeWidgetDataStaticState, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Blittable | ValueType in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IRimeWidgetDataStaticState
	{
		/// <remarks>
		/// FieldFlagChanged0: 'UInt8' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Madden26.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, Excalibur, Morrison, PVZGW3, Roboto.<br/>
		/// </remarks>
		byte FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReverseHandle: 'RimeReverseHandle' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IRimeReverseHandle ReverseHandle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LayoutInfoHandle: 'RimeReverseHandle' in PVZGW3, Roboto, Talladega.<br/>
		/// Flags: none in PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		IRimeReverseHandle LayoutInfoHandle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
