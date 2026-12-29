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
	/// FootballCrowdAgentVariationsConfigStruct, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IFootballCrowdAgentVariationsConfigStruct
	{
		/// <remarks>
		/// TeamSpecificVariationSettingsList: 'FootballTeamSpecificVariationConfig[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<IFootballTeamSpecificVariationConfig> TeamSpecificVariationSettingsList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CustomAgentVariationsSettingsList: 'SportsCrowdVariationSettingsList' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		ISportsCrowdVariationSettingsList? CustomAgentVariationsSettingsList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CrowdAgentType: 'AgentType' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0 in Madden25, Madden26.<br/>
		/// </remarks>
		AgentType CrowdAgentType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
