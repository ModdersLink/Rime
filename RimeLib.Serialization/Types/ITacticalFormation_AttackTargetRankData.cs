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
	/// TacticalFormation_AttackTargetRankData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Morrison.<br/>
	/// </remarks>
	public interface ITacticalFormation_AttackTargetRankData
	{
		/// <remarks>
		/// AttackCircleData: 'TacticalFormation_AttackTargetRankCircleData[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<ITacticalFormation_AttackTargetRankCircleData> AttackCircleData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MemberScore: 'FloatProvider' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IFloatProvider? MemberScore
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkipPositionAssignment: 'BoolProvider' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IBoolProvider? SkipPositionAssignment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MemberFilter: 'BoolProvider' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IBoolProvider? MemberFilter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TakeZeroSectorRoleByRank: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool TakeZeroSectorRoleByRank
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MayBlockOtherParticipants: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: true in Morrison.<br/>
		/// </remarks>
		bool MayBlockOtherParticipants
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
