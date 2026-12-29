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
	/// DynamicFireCellFXAsset, declared in Beyond, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IDynamicFireCellFXAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// SmokeEffect: 'EffectBlueprint[]' in Beyond, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Beyond, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IList<IEffectBlueprint?> SmokeEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CellFXList: 'CellFX[]' in Beyond, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Beyond, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IList<ICellFX?> CellFXList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinSmokeSeparationDistance: 'QualityScalableFloat' in Beyond, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Beyond, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Kingston, Madden25, Madden26, Morrison, PVZGW2, Talladega, Warsaw, Whiteshark, Blittable | Homogeneous in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Default: { Low: 5.0, Medium: 5.0, High: 5.0, Ultra: 5.0 } in Beyond, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Roboto, Talladega, Warsaw, Whiteshark, { Low: 5.0, Medium: 5.0, High: 5.0, Ultra: 5.0, Cinematic: 5.0 } in Walrus.<br/>
		/// </remarks>
		IQualityScalableFloat MinSmokeSeparationDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
