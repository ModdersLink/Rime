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
	/// TargetComputerScoringSettings, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface ITargetComputerScoringSettings :
		IDataContainer
	{
		/// <remarks>
		/// ScoreOverDistance: 'FloatCurve' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IFloatCurve? ScoreOverDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScoreOverAngle: 'FloatCurve' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IFloatCurve? ScoreOverAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnemyTargetPrioritisationSettings: 'TargetPrioritisationSettings' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		ITargetPrioritisationSettings? EnemyTargetPrioritisationSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FriendlyTargetPrioritisationSettings: 'TargetPrioritisationSettings' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		ITargetPrioritisationSettings? FriendlyTargetPrioritisationSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NeutralTargetPrioritisationSettings: 'TargetPrioritisationSettings' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		ITargetPrioritisationSettings? NeutralTargetPrioritisationSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RigidBodyTargetableTargetScoreMultiplier: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0.01 in Incom.<br/>
		/// </remarks>
		float RigidBodyTargetableTargetScoreMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
