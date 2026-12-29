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
	/// MiniGameScenarioRep, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IMiniGameScenarioRep :
		IAsset
	{
		/// <remarks>
		/// AppearanceOverrideList: 'PlayerAppearanceOverride[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<IPlayerAppearanceOverride?> AppearanceOverrideList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScenerioRepSettings: 'ScenarioRepSettings' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IScenarioRepSettings? ScenerioRepSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MiniGamePropList: 'MiniGameProp_Base[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<IMiniGameProp_Base?> MiniGamePropList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RepStateMachineList: 'StateMachine[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<IStateMachine?> RepStateMachineList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InstructionList: 'ScenarioRepInstructions[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<IScenarioRepInstructions> InstructionList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MiniGameHotSpotList: 'MiniGameHotSpot_Base[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<IMiniGameHotSpot_Base?> MiniGameHotSpotList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InstructionDisplay: 'InstructionDisplayEnum' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0 in Madden25, Madden26.<br/>
		/// </remarks>
		InstructionDisplayEnum InstructionDisplay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UserSettings: 'MiniGameUserSettings' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IMiniGameUserSettings? UserSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InDevelopmentSettings: 'InDevRepSettings' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: { IsMultiplayerRep: false } in Madden26.<br/>
		/// </remarks>
		IInDevRepSettings InDevelopmentSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
