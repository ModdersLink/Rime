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
	/// PlayerCQCComponentData, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface IPlayerCQCComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// SwarmerAttachPoints: 'SwarmerAttachPoints[]' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IList<ISwarmerAttachPoints> SwarmerAttachPoints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugDatas: 'CQCDebugDatas' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		ICQCDebugDatas? DebugDatas
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultCQCSettings: 'CQCSettings' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		ICQCSettings? DefaultCQCSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaximumValueSwarmerAttackGauge: 'FloatProvider' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IFloatProvider? MaximumValueSwarmerAttackGauge
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PositionClearance: 'ArchetypePositionClearanceCheck[]' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IList<IArchetypePositionClearanceCheck> PositionClearance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SwarmerAttackTimePerNumber: 'Float32[]' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IList<float> SwarmerAttackTimePerNumber
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Scenarios: 'EnemyScenarios[]' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IList<IEnemyScenarios> Scenarios
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AntBindings: 'CQCAntBinding' in Beyond.<br/>
		/// Flags: Blittable in Beyond.<br/>
		/// Default: { ScenarioVariationIndex: { AssetGuid: "00000000-0000-0000-0000-000000000000" } } in Beyond.<br/>
		/// </remarks>
		ICQCAntBinding AntBindings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxYOffsetBetweenTargets: 'Float32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0.2 in Beyond.<br/>
		/// </remarks>
		float MaxYOffsetBetweenTargets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultSwarmerAttackTime: 'Float32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 1.0 in Beyond.<br/>
		/// </remarks>
		float DefaultSwarmerAttackTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerAttackCooldown: 'Float32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0.5 in Beyond.<br/>
		/// </remarks>
		float PlayerAttackCooldown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
