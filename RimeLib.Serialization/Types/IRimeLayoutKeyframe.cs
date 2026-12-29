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
	/// RimeLayoutKeyframe, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega, Blittable | Homogeneous | ValueType in PVZGW3, Roboto.<br/>
	/// </remarks>
	public interface IRimeLayoutKeyframe
	{
		/// <remarks>
		/// Layout: 'RimeAxisLayoutData' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega, Blittable | Homogeneous in PVZGW3, Roboto.<br/>
		/// Default: { SizingWeight: 0.0, SizingPivot: 0.0, OffsetStart: 0.0, AnchorStart: 0.0, AnchorEnd: 0.0, OffsetEnd: 0.0 } in Beyond, FC25, Madden25, Madden26, Talladega, { _field_0xc2e489a0: 0.0, _field_0xc9922b3e: 0.0, _field_0xf2782ec9: 0.0, _field_0x007b1b63: 0.0, SizingPivot: 0.0, SizingWeight: 1.0 } in Dingo, { OffsetStart: 0.0, OffsetEnd: 0.0, AnchorStart: 0.0, SizingPivot: 0.0, AnchorEnd: 0.0, SizingWeight: 1.0 } in Dingo_1.0.32.5, { SizingWeight: 1.0, SizingPivot: 0.0, OffsetStart: 0.0, AnchorStart: 0.0, AnchorEnd: 0.0, OffsetEnd: 0.0 } in Excalibur, FC26, Kingston, { AnchorStart: 0.0, SizingWeight: 1.0, SizingPivot: 0.0, OffsetEnd: 0.0, AnchorEnd: 0.0, OffsetStart: 0.0 } in Glacier, { OffsetStart: 0.0, SizingWeight: 1.0, SizingPivot: 0.0, AnchorEnd: 0.0, OffsetEnd: 0.0, AnchorStart: 0.0 } in Morrison, { AnchorStart: 0.0, AnchorEnd: 0.0, OffsetEnd: 0.0, OffsetStart: 0.0, SizingPivot: 0.0, SizingWeight: 1.0 } in PVZGW3, { OffsetEnd: 0.0, AnchorEnd: 0.0, SizingWeight: 1.0, OffsetStart: 0.0, SizingPivot: 0.0, AnchorStart: 0.0 } in Roboto.<br/>
		/// </remarks>
		IRimeAxisLayoutData Layout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InterpolationMode: 'PropertyInterpolationMode' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		PropertyInterpolationMode InterpolationMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Time: 'Float32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0.0 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		float Time
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InterpolationType: 'PropertyInterpolationType' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		PropertyInterpolationType InterpolationType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
