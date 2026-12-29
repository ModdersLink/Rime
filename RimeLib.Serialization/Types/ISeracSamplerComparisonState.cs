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
	/// SeracSamplerComparisonState, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
	/// </remarks>
	public interface ISeracSamplerComparisonState
	{
		/// <remarks>
		/// SamplerParams: 'SamplerParams' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Default: { MagFilterMode: 1, AddressModeU: 0, MipFilterMode: 1, AddressModeV: 0, BorderColor: 2, AddressModeW: 0, MinFilterMode: 1, ComparisonFunc: 0, MinLod: 0, MaxAnisotropy: 0, MaxLod: 15 } in Beyond, Excalibur, Kingston, Talladega, { _field_0x4393c308: 1, AnisotropicQuality: 19, _field_0x69f18dec: 0, _field_0x5eff8134: 1, ComparisonFunc: 0, _field_0xb49ae2ef: 1, _field_0x68da539a: 0, _field_0xb9168aec: 0, BorderColor: 2, MinLod: 0, MaxLod: 15 } in Dingo, { MagFilterMode: 1, AnisotropicQuality: 19, MipFilterMode: 1, BorderColor: 2, ComparisonFunc: 0, AddressModeU: 0, MinFilterMode: 1, AddressModeV: 0, AddressModeW: 0, MaxLod: 15, MinLod: 0 } in Dingo_1.0.32.5, { MagFilterMode: 1, AddressModeU: 0, MipFilterMode: 1, AddressModeV: 0, BorderColor: 2, ComparisonFunc: 0, AddressModeW: 0, MinFilterMode: 1, AnisotropicQuality: 19, MinLod: 0, MaxLod: 15 } in FC25, FC26, Madden25, { AddressModeV: 0, MagFilterMode: 1, BorderColor: 2, AddressModeU: 0, AnisotropicQuality: 19, MinFilterMode: 1, ComparisonFunc: 0, AddressModeW: 0, MipFilterMode: 1, MinLod: 0, MaxLod: 15 } in Glacier, { MagFilterMode: 1, AddressModeU: 0, MipFilterMode: 1, AddressModeV: 0, BorderColor: 2, ComparisonFunc: 0, AddressModeW: 0, MinFilterMode: 1, AnisotropicQuality: 17, MinLod: 0, MaxLod: 15 } in Madden26, { MagFilterMode: 1, BorderColor: 2, AddressModeU: 0, MinFilterMode: 1, MipFilterMode: 1, AddressModeW: 0, ComparisonFunc: 0, AddressModeV: 0, MinLod: 0, MaxAnisotropy: 0, MaxLod: 15 } in Morrison.<br/>
		/// </remarks>
		ISamplerParams SamplerParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
