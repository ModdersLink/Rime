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
	/// CreatureLocoBindings, declared in Incom, Pamplona, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Pamplona, Walrus.<br/>
	/// </remarks>
	public interface ICreatureLocoBindings :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// StateParameters: 'LocomotionParamBlock[]' in Incom, Walrus.<br/>
		/// Flags: none in Incom, Walrus.<br/>
		/// </remarks>
		IList<ILocomotionParamBlock?> StateParameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CommonBinding: 'CreatureCommonBinding' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// Default: { CanLeaveState: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WarpAngle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, BreakoutEarly: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EarlyOutBranchTypes: null } in Pamplona.<br/>
		/// </remarks>
		ICreatureCommonBinding CommonBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MiscBinding: 'CreatureMiscBinding' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// Default: { AntInLocoSystem: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AntInProxyController: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AntEnableSteering: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CurrentSpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PathSteering: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RelativeSteering: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RawDelatTraj: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TargetSpeedMode: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TransitionSpeedMode: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TriggerSpeedTransition: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AccelDecelPhase: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Pamplona.<br/>
		/// </remarks>
		ICreatureMiscBinding MiscBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IdleBinding: 'CreatureIdleBinding' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// Default: { AntInIdle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AntInIdleTurn: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IdleTurnAngle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IdleTurnTrigger: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Pamplona.<br/>
		/// </remarks>
		ICreatureIdleBinding IdleBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocoBinding: 'CreatureLocoBinding' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// Default: { AntInLoco: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LocoTurnPhase: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LocoEndPhase: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Pamplona.<br/>
		/// </remarks>
		ICreatureLocoBinding LocoBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocoContextDatabase: 'AntRef' in Pamplona.<br/>
		/// Flags: Blittable in Pamplona.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Pamplona.<br/>
		/// </remarks>
		IAntRef LocoContextDatabase
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartBinding: 'CreatureStartBinding' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// Default: { AntInStart: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AntInIdle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, StartFacingOffset: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, StartMotionDelta: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, StartTrigger: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Pamplona.<br/>
		/// </remarks>
		ICreatureStartBinding StartBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartContextDatabase: 'AntRef' in Pamplona.<br/>
		/// Flags: Blittable in Pamplona.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Pamplona.<br/>
		/// </remarks>
		IAntRef StartContextDatabase
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StopBinding: 'CreatureStopBinding' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// Default: { AntInStop: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, StopAngle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, StopRelativeFacingAngle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, StopPhase: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, StopTrigger: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Pamplona.<br/>
		/// </remarks>
		ICreatureStopBinding StopBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StopContextDatabase: 'AntRef' in Pamplona.<br/>
		/// Flags: Blittable in Pamplona.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Pamplona.<br/>
		/// </remarks>
		IAntRef StopContextDatabase
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TurnBinding: 'CreatureTurnBinding' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// Default: { AntInTurn: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TurnAngle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TurnPhase: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TurnTrigger: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Pamplona.<br/>
		/// </remarks>
		ICreatureTurnBinding TurnBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TurnContextDatabase: 'AntRef' in Pamplona.<br/>
		/// Flags: Blittable in Pamplona.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Pamplona.<br/>
		/// </remarks>
		IAntRef TurnContextDatabase
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AccelContextDatabase: 'AntRef' in Pamplona.<br/>
		/// Flags: Blittable in Pamplona.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Pamplona.<br/>
		/// </remarks>
		IAntRef AccelContextDatabase
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayAnimationBinding: 'CreaturePlayAnimationBinding' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// Default: { PlayAnimationTrigger: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, BranchInPhase: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AlignTranslation: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AlignFacingRotation: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AntInPlayAnimation: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Pamplona.<br/>
		/// </remarks>
		ICreaturePlayAnimationBinding PlayAnimationBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
