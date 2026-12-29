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
	/// ExpressionMetaStructPatch, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
	/// </remarks>
	public interface IExpressionMetaStructPatch
	{
		/// <remarks>
		/// Value: 'BoxedValueRef' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		BoxedValueRef Value
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RegisterOffset: 'UInt32' in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Default: 0 in Excalibur, Kingston, Morrison, PVZGW3, Roboto.<br/>
		/// </remarks>
		uint RegisterOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Register: 'ExpressionRegister' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { page: 4294967295, Offset: 4294967295 } in Dingo, Dingo_1.0.32.5, { page: 4294967295, offset: 4294967295 } in FC26, Madden26, { Offset: 4294967295, page: 4294967295 } in Glacier.<br/>
		/// </remarks>
		IExpressionRegister Register
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
