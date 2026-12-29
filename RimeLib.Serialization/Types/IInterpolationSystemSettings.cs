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
	/// InterpolationSystemSettings, declared in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
	/// </remarks>
	public interface IInterpolationSystemSettings :
		ISystemSettings
	{
		/// <remarks>
		/// SmoothFrequencyBasedObjectNudgeCalculatorSettings: 'SmoothFrequencyBasedObjectNudgeCalculatorSettings' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { MaximumNudge: 4.0, ObjectNudgeDataAgeLimit: 8.0, MaximumNudgeSpeed: 0.2, TimeNudgeBias: 0.128 } in Dingo, { MaximumNudge: 4.0, MaximumNudgeSpeed: 0.2, ObjectNudgeDataAgeLimit: 8.0, TimeNudgeBias: 0.128 } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		ISmoothFrequencyBasedObjectNudgeCalculatorSettings SmoothFrequencyBasedObjectNudgeCalculatorSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FrequencyBasedObjectNudgeCalculatorSettings: 'FrequencyBasedObjectNudgeCalculatorSettings' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { ObjectNudgeDataAgeLimit: 2.0, MaximumNudge: 2.0, MaximumNudgeSpeed: 1.0 } in Dingo, { MaximumNudge: 2.0, ObjectNudgeDataAgeLimit: 2.0, MaximumNudgeSpeed: 1.0 } in Dingo_1.0.32.5, { MaximumNudgeSpeed: 1.0, ObjectNudgeDataAgeLimit: 2.0, MaximumNudge: 2.0 } in FC26, Glacier, Madden26.<br/>
		/// </remarks>
		IFrequencyBasedObjectNudgeCalculatorSettings FrequencyBasedObjectNudgeCalculatorSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Memory: 'InterpolationSystemMemorySettings' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: { MaxUnusedElementRatioBeforeTrim: 0.55, EnableObjectVectorTrimming: true } in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		IInterpolationSystemMemorySettings Memory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxQueueTimeDelta: 'Float32' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 100.0 in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		float MaxQueueTimeDelta
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeUntilObjectSleep: 'Float32' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 2.33 in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		float TimeUntilObjectSleep
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PartialStatePoolSize: 'UInt32' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		uint PartialStatePoolSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Stats: 'InterpolationSystemStatsSettings' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: { StorageStats: true, Enabled: false, TimeStats: true, ObjectRegistry: false } in Dingo, { StorageStats: true, TimeStats: true, Enabled: false, ObjectRegistry: false } in Dingo_1.0.32.5, { TimeStats: true, ObjectRegistry: false, Enabled: false, StorageStats: true } in Glacier.<br/>
		/// </remarks>
		IInterpolationSystemStatsSettings Stats
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
