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
	/// ScenarioEntryStitchExtensionAsset, declared in Dingo, Dingo_1.0.32.5, FC25, Glacier, Madden25.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC25, Glacier, Madden25.<br/>
	/// </remarks>
	public interface IScenarioEntryStitchExtensionAsset :
		IScenarioConfigBoundExtensionAsset
	{
		/// <remarks>
		/// StitchEnabled: 'AntAsset' in Dingo, Dingo_1.0.32.5, FC25, Glacier, Madden25.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, Glacier, Madden25.<br/>
		/// </remarks>
		IAntAsset? StitchEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SlotData: 'ScenarioEntryStitchSlotAsset[]' in Dingo, Dingo_1.0.32.5, FC25, Glacier, Madden25.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, Glacier, Madden25.<br/>
		/// </remarks>
		IList<IScenarioEntryStitchSlotAsset?> SlotData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StitchTicksMin: 'Float32' in Dingo, Dingo_1.0.32.5, FC25, Glacier, Madden25.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: 4.0 in Dingo, Dingo_1.0.32.5, FC25, Glacier, Madden25.<br/>
		/// </remarks>
		float StitchTicksMin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
