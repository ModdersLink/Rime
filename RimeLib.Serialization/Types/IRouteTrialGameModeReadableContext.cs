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
	/// RouteTrialGameModeReadableContext, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// Default of GameModeReadableContext.GameModeType: 9 in Excalibur.<br/>
	/// </remarks>
	public interface IRouteTrialGameModeReadableContext :
		ICheckpointGameModeReadableContext
	{
		/// <remarks>
		/// LocalScoringInfo: 'LocalScoringInfo' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// Default: { RecentActionList: { Actions: null }, TotalScore: 0.0, HeatLevel: 0, CurrentActionScore: 0.0, CurrentMultiplier: 0.0, HumansInProximity: 0, IsScoringAvailable: true, IsActionInProgress: false } in Excalibur.<br/>
		/// </remarks>
		ILocalScoringInfo LocalScoringInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TrialInfo: 'TrialInfo[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<ITrialInfo> TrialInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EntrantArray: 'TrialEntrantArray' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// Default: { EntrantData: null } in Excalibur.<br/>
		/// </remarks>
		ITrialEntrantArray EntrantArray
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ModeDescription: 'CString' in Excalibur.<br/>
		/// Flags: LayoutImmutable in Excalibur.<br/>
		/// Default: "" in Excalibur.<br/>
		/// </remarks>
		string ModeDescription
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EntrantGroupArray: 'TrialLeaderboardGroupArray' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// Default: { EntrantData: null } in Excalibur.<br/>
		/// </remarks>
		ITrialLeaderboardGroupArray EntrantGroupArray
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RemainingCountdown: 'Float32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 0.0 in Excalibur.<br/>
		/// </remarks>
		float RemainingCountdown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GroupScore: 'Float32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 0.0 in Excalibur.<br/>
		/// </remarks>
		float GroupScore
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsInCountdown: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: false in Excalibur.<br/>
		/// </remarks>
		bool IsInCountdown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TeleportOnCompletion: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: false in Excalibur.<br/>
		/// </remarks>
		bool TeleportOnCompletion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
