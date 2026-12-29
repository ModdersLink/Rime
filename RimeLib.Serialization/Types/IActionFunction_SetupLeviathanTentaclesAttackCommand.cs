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
	/// ActionFunction_SetupLeviathanTentaclesAttackCommand, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface IActionFunction_SetupLeviathanTentaclesAttackCommand :
		IActionFunctionEvent
	{
		/// <remarks>
		/// AttackTentacleKey: 'BlackboardKey' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IBlackboardKey? AttackTentacleKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Who: 'EntityProvider' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IEntityProvider? Who
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttackCommandKey: 'BlackboardKey' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IBlackboardKey? AttackCommandKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Target: 'EntityProvider' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IEntityProvider? Target
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttackTargetTransform: 'BlackboardKey' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IBlackboardKey? AttackTargetTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttackNewSocketTransform: 'BlackboardKey' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IBlackboardKey? AttackNewSocketTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tentacles: 'TentacleEntry[]' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IList<ITentacleEntry> Tentacles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TentacleAttackCooldownKey: 'BlackboardKey' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IBlackboardKey? TentacleAttackCooldownKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttackTypeKey: 'BlackboardKey' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IBlackboardKey? AttackTypeKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ThrustDistanceThreshold: 'Float32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 20.0 in Beyond.<br/>
		/// </remarks>
		float ThrustDistanceThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxThrustDistanceCylinderRadius: 'Float32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 6.0 in Beyond.<br/>
		/// </remarks>
		float MaxThrustDistanceCylinderRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
