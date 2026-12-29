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
	/// TimingConstantData, declared in MOHW, Venice.
	/// </summary>
	/// <remarks>
	/// Flags: Class in MOHW, Venice.<br/>
	/// </remarks>
	public interface ITimingConstantData :
		IAsset
	{
		/// <summary>
		/// The type of TimingConstantData.PriorityClasses, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IDataContainer?&gt;: 'DataContainer[]' from MOHW.<br/>
		/// IList&lt;IBotPriorityConfigData?&gt;: 'BotPriorityConfigData[]' from Venice.<br/>
		/// </remarks>
		public union PriorityClassesUnion(IList<IDataContainer?>, IList<IBotPriorityConfigData?>);

		/// <remarks>
		/// UpdateTimePerFrame: 'Float32' in MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, Venice.<br/>
		/// Default: 0.0 in Venice.<br/>
		/// </remarks>
		float UpdateTimePerFrame
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SubsystemTimeParts: 'SubsystemTimingConfigData' in MOHW, Venice.<br/>
		/// Flags: none in MOHW, Venice.<br/>
		/// Default: { Sensing: 0.1, Evaluation: 0.05, GoalUpdates: 0.01, IntentUpdates: 0.01, BehaviourSelection: 0.1, BehaviourExecution: 0.05 } in Venice.<br/>
		/// </remarks>
		ISubsystemTimingConfigData SubsystemTimeParts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PriorityClasses: 'DataContainer[]' in MOHW, 'BotPriorityConfigData[]' in Venice.<br/>
		/// Flags: none in MOHW, Venice.<br/>
		/// </remarks>
		PriorityClassesUnion PriorityClasses
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
