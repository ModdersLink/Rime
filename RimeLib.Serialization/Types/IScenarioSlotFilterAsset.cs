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
	/// ScenarioSlotFilterAsset, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Morrison.<br/>
	/// </remarks>
	public interface IScenarioSlotFilterAsset :
		IGateNodeParamsAsset
	{
		/// <remarks>
		/// FilterTags: 'ScenarioSlotFilterTag[]' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Morrison.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Morrison.<br/>
		/// </remarks>
		IList<IScenarioSlotFilterTag?> FilterTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassiveOnly: 'Boolean' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden25.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Blittable | LayoutImmutable in Madden25.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden25.<br/>
		/// </remarks>
		bool PassiveOnly
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
