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
	/// ExpressionShaderResourceParameter, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | LayoutImmutable | ValueType in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable | ValueType in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
	/// </remarks>
	public interface IExpressionShaderResourceParameter
	{
		/// <summary>
		/// The type of ExpressionShaderResourceParameter.type, which differs between games.
		/// </summary>
		/// <remarks>
		/// ulong: 'UInt64' from Beyond, Excalibur, Morrison.<br/>
		/// byte: 'UInt8' from Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		public union typeUnion(ulong, byte);

		/// <remarks>
		/// data: 'UInt64' in Beyond, Excalibur, FC25, FC26, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Madden25, Morrison, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in Beyond, Excalibur, FC26, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		ulong data
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// type: 'UInt64' in Beyond, Excalibur, Morrison, 'UInt8' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Madden25, Morrison, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		typeUnion type
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Data: 'UInt64' in Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		ulong Data
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// extra0: 'UInt8' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		byte extra0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// extra1: 'UInt16' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		ushort extra1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// extra2: 'UInt32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		uint extra2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
