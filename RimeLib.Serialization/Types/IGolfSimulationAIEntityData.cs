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
	/// GolfSimulationAIEntityData, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// </remarks>
	public interface IGolfSimulationAIEntityData :
		IEntityData
	{
		/// <remarks>
		/// CoursesData: 'GolfSimulationAICourseListAsset' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IGolfSimulationAICourseListAsset? CoursesData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GolferID: 'CString' in Talladega.<br/>
		/// Flags: LayoutImmutable in Talladega.<br/>
		/// Default: "" in Talladega.<br/>
		/// </remarks>
		string GolferID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SettingsInfo: 'GolfSimulationAIInputInfo' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IGolfSimulationAIInputInfo? SettingsInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SimulationParameters: 'GolfSimulationAIParameters' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IGolfSimulationAIParameters? SimulationParameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoostedGolfers: 'GolfSimulationAIBoostedGolfers' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// Default: { Entries: null } in Talladega.<br/>
		/// </remarks>
		IGolfSimulationAIBoostedGolfers BoostedGolfers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GolferRatings: 'GolfSimulationAIGolferSkillRatings' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { ApproachRecovery: 0.0, Power: 0.0, Putting: 0.0, ApproachControl: 0.0, DrivingAccuracy: 0.0, ShortGameControl: 0.0, OVR: 0.0, ShortGameRecovery: 0.0, DrivingControl: 0.0, ApproachAccuracy: 0.0, ShortGameAccuracy: 0.0 } in Talladega.<br/>
		/// </remarks>
		IGolfSimulationAIGolferSkillRatings GolferRatings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Realm: 'Realm' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0 in Talladega.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartIndex: 'Int32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0 in Talladega.<br/>
		/// </remarks>
		int StartIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugRandomizerSeed: 'UInt32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0 in Talladega.<br/>
		/// </remarks>
		uint DebugRandomizerSeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EndIndex: 'Int32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 18 in Talladega.<br/>
		/// </remarks>
		int EndIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugNumSimulations: 'UInt32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0 in Talladega.<br/>
		/// </remarks>
		uint DebugNumSimulations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
