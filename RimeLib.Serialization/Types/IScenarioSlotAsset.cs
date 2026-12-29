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
	/// ScenarioSlotAsset, declared in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Morrison.<br/>
	/// </remarks>
	public interface IScenarioSlotAsset :
		IScenarioSchemaEnumDataEntryAsset
	{
		/// <remarks>
		/// SlotRelativeFilters: 'AntAsset[]' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Morrison.<br/>
		/// Flags: none in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Morrison.<br/>
		/// </remarks>
		IList<IAntAsset?> SlotRelativeFilters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeightPerRelativeFilter: 'Float32' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Morrison.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: 0.0 in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Morrison.<br/>
		/// </remarks>
		float WeightPerRelativeFilter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AssociatedRolesMask: 'UInt32' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Morrison.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: 0 in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Morrison.<br/>
		/// </remarks>
		uint AssociatedRolesMask
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
