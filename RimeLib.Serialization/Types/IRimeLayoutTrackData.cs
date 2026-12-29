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
	/// RimeLayoutTrackData, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
	/// </remarks>
	public interface IRimeLayoutTrackData :
		IPropertyTrackBaseData,
		I_type_0xaf85b615
	{
		/// <remarks>
		/// Keyframes: 'RimeLayoutKeyframe[]' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		IList<IRimeLayoutKeyframe> Keyframes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultValue: 'RimeAxisLayoutData' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Default: { _field_0xc2e489a0: 0.0, _field_0xc9922b3e: 0.0, _field_0xf2782ec9: 0.0, _field_0x007b1b63: 0.0, SizingPivot: 0.0, SizingWeight: 1.0 } in Dingo, { OffsetStart: 0.0, OffsetEnd: 0.0, AnchorStart: 0.0, SizingPivot: 0.0, AnchorEnd: 0.0, SizingWeight: 1.0 } in Dingo_1.0.32.5, { SizingWeight: 1.0, SizingPivot: 0.0, OffsetStart: 0.0, AnchorStart: 0.0, AnchorEnd: 0.0, OffsetEnd: 0.0 } in FC25, FC26, Madden25, Madden26, { AnchorStart: 0.0, SizingWeight: 1.0, SizingPivot: 0.0, OffsetEnd: 0.0, AnchorEnd: 0.0, OffsetStart: 0.0 } in Glacier.<br/>
		/// </remarks>
		IRimeAxisLayoutData DefaultValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
