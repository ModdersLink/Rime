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
	/// CompletedMissionData, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in DAI.<br/>
	/// </remarks>
	public interface ICompletedMissionData
	{
		/// <remarks>
		/// CodexEntry: 'Int32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0 in DAI.<br/>
		/// </remarks>
		int CodexEntry
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpecialistThatCompletedMission: 'WarTableEntryType' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: -1 in DAI.<br/>
		/// </remarks>
		WarTableEntryType SpecialistThatCompletedMission
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Reward: 'CompletedMissionRewardInfo' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// Default: { Gold: 0, Influence: 0, Items: null } in DAI.<br/>
		/// </remarks>
		ICompletedMissionRewardInfo Reward
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
