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
	/// ScenarioMatchToleranceAdjusterAsset, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IScenarioMatchToleranceAdjusterAsset :
		IScenarioExtensionAsset
	{
		/// <summary>
		/// The type of ScenarioMatchToleranceAdjusterAsset.AdjustEntriesLinearScale, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IScenarioMatchToleranceAdjustLinearScaleEntry&gt;: 'ScenarioMatchToleranceAdjustLinearScaleEntry[]' from Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25.<br/>
		/// Void: 'Void' from Madden26.<br/>
		/// </remarks>
		public union AdjustEntriesLinearScaleUnion(IList<IScenarioMatchToleranceAdjustLinearScaleEntry>, Void);

		/// <remarks>
		/// AdjustEntriesLinearScale: 'ScenarioMatchToleranceAdjustLinearScaleEntry[]' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, 'Void' in Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		AdjustEntriesLinearScaleUnion AdjustEntriesLinearScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
