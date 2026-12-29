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
	/// RegularHairGroupMetaData, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
	/// </remarks>
	public interface IRegularHairGroupMetaData :
		IHairGroupMetaData,
		ISimableHairGroupMetaData
	{
		/// <remarks>
		/// ProceduralSegmentData: 'ProceduralSettings' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Default: { _field_0xf01a06e9: 0.0, RadiusParameterEnd: 1.0 } in Dingo, { ParameterBegin: 0.0, ParameterEnd: 1.0 } in Dingo_1.0.32.5, { RadiusParameterBegin: 0.0, RadiusParameterEnd: 1.0 } in FC25, FC26, Madden25, { RadiusParameterEnd: 1.0, RadiusParameterBegin: 0.0 } in Glacier.<br/>
		/// </remarks>
		IProceduralSettings ProceduralSegmentData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
