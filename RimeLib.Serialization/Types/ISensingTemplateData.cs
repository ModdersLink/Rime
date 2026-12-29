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
	/// SensingTemplateData, declared in Havana, MOHW, PVZGW1, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana, MOHW, PVZGW1, Venice, Warsaw.<br/>
	/// </remarks>
	public interface ISensingTemplateData :
		IGameSensingTemplateData
	{
		/// <remarks>
		/// AwareForgetTime: 'Float64' in MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, Venice.<br/>
		/// Default: 30.0 in Venice.<br/>
		/// </remarks>
		double AwareForgetTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LostForgetTime: 'Float64' in MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, Venice.<br/>
		/// Default: 60.0 in Venice.<br/>
		/// </remarks>
		double LostForgetTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeUntilUnseenIsLost: 'Float64' in MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, Venice.<br/>
		/// Default: 5.0 in Venice.<br/>
		/// </remarks>
		double TimeUntilUnseenIsLost
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaximumMergeDistance: 'Float32' in MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, Venice.<br/>
		/// Default: 32.0 in Venice.<br/>
		/// </remarks>
		float MaximumMergeDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SenseSharingDelay: 'Float32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		float SenseSharingDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseSenseSharing: 'Boolean' in MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, Venice.<br/>
		/// Default: true in Venice.<br/>
		/// </remarks>
		bool UseSenseSharing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RelaxedLimits: 'SensingLimits' in MOHW, Venice.<br/>
		/// Flags: none in MOHW, Venice.<br/>
		/// Default: { HearingDistance: -1.0, HearingCutoff: -1.0, ViewAngle: -1.0, ViewDistance: -1.0, PeripheralViewAngle: -1.0, PeripheralViewDistance: -1.0, PeripheralMovementCutoff: -1.0 } in Venice.<br/>
		/// </remarks>
		ISensingLimits RelaxedLimits
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReadyLimits: 'SensingLimits' in MOHW, Venice.<br/>
		/// Flags: none in MOHW, Venice.<br/>
		/// Default: { HearingDistance: -1.0, HearingCutoff: -1.0, ViewAngle: -1.0, ViewDistance: -1.0, PeripheralViewAngle: -1.0, PeripheralViewDistance: -1.0, PeripheralMovementCutoff: -1.0 } in Venice.<br/>
		/// </remarks>
		ISensingLimits ReadyLimits
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CombatLimits: 'SensingLimits' in MOHW, Venice.<br/>
		/// Flags: none in MOHW, Venice.<br/>
		/// Default: { HearingDistance: -1.0, HearingCutoff: -1.0, ViewAngle: -1.0, ViewDistance: -1.0, PeripheralViewAngle: -1.0, PeripheralViewDistance: -1.0, PeripheralMovementCutoff: -1.0 } in Venice.<br/>
		/// </remarks>
		ISensingLimits CombatLimits
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugText: 'CString' in MOHW, Venice.<br/>
		/// Flags: LayoutImmutable in MOHW, Venice.<br/>
		/// Default: "" in MOHW, Venice.<br/>
		/// </remarks>
		string DebugText
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NoticeBullets: 'Boolean' in MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, Venice.<br/>
		/// Default: true in Venice.<br/>
		/// </remarks>
		bool NoticeBullets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowedToPlaySurprise: 'Boolean' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		bool AllowedToPlaySurprise
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowedToInvestigatePlayer: 'Boolean' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		bool AllowedToInvestigatePlayer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaximumAlertDistance: 'Float32' in Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Venice.<br/>
		/// Default: 64.0 in Venice.<br/>
		/// </remarks>
		float MaximumAlertDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaximumReadinessRaiseDistance: 'Float32' in Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Venice.<br/>
		/// Default: 96.0 in Venice.<br/>
		/// </remarks>
		float MaximumReadinessRaiseDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
