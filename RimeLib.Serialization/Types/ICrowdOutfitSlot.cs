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
	/// CrowdOutfitSlot, declared in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Pamplona, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Pamplona, Roboto, Talladega.<br/>
	/// </remarks>
	public interface ICrowdOutfitSlot
	{
		/// <summary>
		/// The type of CrowdOutfitSlot.Parts, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IWeightedSwarmAppearanceItem&gt;: 'WeightedSwarmAppearanceItem[]' from Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// IList&lt;IWeightedCrowdAppearanceItemData&gt;: 'WeightedCrowdAppearanceItemData[]' from Pamplona.<br/>
		/// </remarks>
		public union PartsUnion(IList<IWeightedSwarmAppearanceItem>, IList<IWeightedCrowdAppearanceItemData>);

		/// <remarks>
		/// Parts: 'WeightedSwarmAppearanceItem[]' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega, 'WeightedCrowdAppearanceItemData[]' in Pamplona.<br/>
		/// Flags: none in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Pamplona, Roboto, Talladega.<br/>
		/// </remarks>
		PartsUnion Parts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CrowdPart: 'CrowdPartType' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 780854466 in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		CrowdPartType CrowdPart
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Name: 'CString' in FC25, FC26, Glacier, Madden25, Madden26, Talladega.<br/>
		/// Flags: LayoutImmutable in FC25, Madden25, Talladega, none in FC26, Glacier, Madden26.<br/>
		/// Default: "" in FC25, FC26, Glacier, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		string Name
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
