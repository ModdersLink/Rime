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
	/// IncomTurretTargetingLogicParameters, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface IIncomTurretTargetingLogicParameters :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// MinStickToTargetTime: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 5.0 in Incom.<br/>
		/// </remarks>
		float MinStickToTargetTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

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
		/// ScoreOverTimeSinceLastAttacked: 'FloatCurve' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IFloatCurve? ScoreOverTimeSinceLastAttacked
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetPrioritisationSettings: 'TargetPrioritisationSettings' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		ITargetPrioritisationSettings? TargetPrioritisationSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxStickToTargetTime: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 8.0 in Incom.<br/>
		/// </remarks>
		float MaxStickToTargetTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxOutOfRangeTime: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 3.0 in Incom.<br/>
		/// </remarks>
		float MaxOutOfRangeTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
