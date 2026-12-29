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
	/// FIFACrowdCluster, declared in FC25, FC26, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IFIFACrowdCluster :
		IOBBData
	{
		/// <remarks>
		/// flagDistribution: 'CrowdFlagDistributionSettings' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { OversizeFlagRadiusToOtherMin: 2.5, LargeFlagCutOffRadius: 0.18, OversizeFlagRadiusToSameMax: 5.0, LargeFlagRadiusToOtherMin: 1.5, OversizeFlagRadiusToSameMin: 4.0, CenterBias: 1, StandardFlagRadiusToOtherMax: 1.0, StandardFlagCutOffRadius: 0.8, OversizeFlagCutOffRadius: 0.1, StandardFlagRadiusToSameMax: 1.3, DoubleFlagCutOffRadius: 0.07, DoubleFlagRadiusToOtherMin: 1.0, LargeFlagRadiusToSameMin: 2.5, StandardFlagRadiusToSameMin: 1.0, LargeFlagRadiusToOtherMax: 2.0, DoubleFlagRadiusToOtherMax: 1.0, Randomness: 0.4, DoubleFlagRadiusToSameMax: 3.5, DoubleFlagRadiusToSameMin: 3.0, OversizeFlagRadiusToOtherMax: 2.5, LargeFlagRadiusToSameMax: 4.0, StandardFlagRadiusToOtherMin: 1.0 } in FC25, FC26.<br/>
		/// </remarks>
		ICrowdFlagDistributionSettings flagDistribution
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// crowdClusterType: 'CrowdClusterTypes' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: -1 in FC25, FC26, Madden25.<br/>
		/// </remarks>
		CrowdClusterTypes crowdClusterType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// crowdMapType: 'CrowdMapType' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: -1 in FC25, FC26, Madden25.<br/>
		/// </remarks>
		CrowdMapType crowdMapType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// crowdCharacterType: 'CrowdCharType' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Madden25.<br/>
		/// </remarks>
		CrowdCharType crowdCharacterType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Randomness: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: -1.0 in Madden25.<br/>
		/// </remarks>
		float Randomness
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxRadius: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: -1.0 in Madden25.<br/>
		/// </remarks>
		float MaxRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CutOffRadius: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: -1.0 in Madden25.<br/>
		/// </remarks>
		float CutOffRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CenterBias: 'Int32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: -1 in Madden25.<br/>
		/// </remarks>
		int CenterBias
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinRadius: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: -1.0 in Madden25.<br/>
		/// </remarks>
		float MinRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
