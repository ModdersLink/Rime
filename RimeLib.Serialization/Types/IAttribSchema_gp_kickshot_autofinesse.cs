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
	/// AttribSchema_gp_kickshot_autofinesse, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IAttribSchema_gp_kickshot_autofinesse :
		IAttribSchema
	{
		/// <remarks>
		/// SHOT_AutoFinesse_PowerBarThresholdBasedOnDistanceFromGK: 'FloatCurve' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IFloatCurve? SHOT_AutoFinesse_PowerBarThresholdBasedOnDistanceFromGK
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SHOT_AutoFinesse_FirstTime_BallSpeedWeight: 'FloatCurve' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IFloatCurve? SHOT_AutoFinesse_FirstTime_BallSpeedWeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SHOT_AutoFinesse_FirstTime_DistFromGoalieWeight: 'FloatCurve' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IFloatCurve? SHOT_AutoFinesse_FirstTime_DistFromGoalieWeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SHOT_AutoFinesse_MinAngleBetweenPosts: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26.<br/>
		/// </remarks>
		float SHOT_AutoFinesse_MinAngleBetweenPosts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SHOT_AutoFinesse_MaxDistanceFromGoal: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26.<br/>
		/// </remarks>
		float SHOT_AutoFinesse_MaxDistanceFromGoal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SHOT_AutoFinesse_MaxDistanceFromOpenGoal: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26.<br/>
		/// </remarks>
		float SHOT_AutoFinesse_MaxDistanceFromOpenGoal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
