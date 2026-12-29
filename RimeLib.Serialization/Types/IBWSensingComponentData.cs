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
	/// BWSensingComponentData, declared in Contact, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, Morrison.<br/>
	/// </remarks>
	public interface IBWSensingComponentData :
		IGameComponentData,
		ISensingComponentData
	{
		/// <remarks>
		/// SenseBlackboardKey: 'UInt32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0 in Contact.<br/>
		/// </remarks>
		uint SenseBlackboardKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SensibleAwareBlackboardElement: 'BlackboardElementData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IBlackboardElementData? SensibleAwareBlackboardElement
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SenseBlackboardElement: 'BlackboardElementData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IBlackboardElementData? SenseBlackboardElement
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Senses: 'SenseData[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<ISenseData?> Senses
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AwareSenseParameters: 'SenseParametersData[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<ISenseParametersData?> AwareSenseParameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultDirective: 'Int32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: -1 in Contact.<br/>
		/// </remarks>
		int DefaultDirective
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DirectiveBlackboardElement: 'BlackboardElementData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IBlackboardElementData? DirectiveBlackboardElement
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DirectiveLockBlackboardElement: 'BlackboardElementData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IBlackboardElementData? DirectiveLockBlackboardElement
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RequestedDirectiveBlackboardElement: 'BlackboardElementData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IBlackboardElementData? RequestedDirectiveBlackboardElement
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RequestedDirectiveLockBlackboardElement: 'BlackboardElementData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IBlackboardElementData? RequestedDirectiveLockBlackboardElement
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CheckAgainstFriendly: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool CheckAgainstFriendly
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CheckAgainstHostile: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: true in Contact.<br/>
		/// </remarks>
		bool CheckAgainstHostile
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CheckAgainstNeutral: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool CheckAgainstNeutral
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttackHostilityExceptions: 'AttackHostilityException[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IAttackHostilityException> AttackHostilityExceptions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SensingInfoBroadcastCondition: 'BoolProvider' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IBoolProvider? SensingInfoBroadcastCondition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SensingInfoBroadcastReceiverHostilityFilter: 'SensibleHostilityFilterType' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 1 in Morrison.<br/>
		/// </remarks>
		SensibleHostilityFilterType SensingInfoBroadcastReceiverHostilityFilter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SensingInfoBroadcastTimeInterval: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 1.0 in Morrison.<br/>
		/// </remarks>
		float SensingInfoBroadcastTimeInterval
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SensingInfoBroadcastSharedInfoHostilityFilter: 'SensibleHostilityFilterType' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 3 in Morrison.<br/>
		/// </remarks>
		SensibleHostilityFilterType SensingInfoBroadcastSharedInfoHostilityFilter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SensingInfoBroadcastRadius: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0.0 in Morrison.<br/>
		/// </remarks>
		float SensingInfoBroadcastRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IgnoreFriendlyRaycastCollisions: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool IgnoreFriendlyRaycastCollisions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IgnoreSensiblesOutsideHardLeash: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: true in Morrison.<br/>
		/// </remarks>
		bool IgnoreSensiblesOutsideHardLeash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
