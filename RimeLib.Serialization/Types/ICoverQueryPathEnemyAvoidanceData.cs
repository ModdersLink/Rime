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
	/// CoverQueryPathEnemyAvoidanceData, declared in Casablanca, Incom, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Casablanca, Incom, Walrus.<br/>
	/// </remarks>
	public interface ICoverQueryPathEnemyAvoidanceData
	{
		/// <remarks>
		/// AvoidHumans: 'CoverQueryPathEnemyAvoidanceByTypeData' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, Walrus.<br/>
		/// Default: { AvoidanceType: 0, AvoidanceInnerRadius: 0.0, AvoidanceOuterRadius: 6.0, AvoidanceHeight: 2.0, LookAheadDistance: -1.0, Enabled: false, CheckNavRaycast: true } in Casablanca, { AvoidanceType: 0, AvoidanceInnerRadius: 0.0, AvoidanceOuterRadius: 6.0, AvoidanceHeight: 2.0, LookAheadDistance: -1.0, Enabled: true, CheckNavRaycast: true } in Incom, Walrus.<br/>
		/// </remarks>
		ICoverQueryPathEnemyAvoidanceByTypeData AvoidHumans
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AvoidAI: 'CoverQueryPathEnemyAvoidanceByTypeData' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, Walrus.<br/>
		/// Default: { AvoidanceType: 0, AvoidanceInnerRadius: 0.0, AvoidanceOuterRadius: 6.0, AvoidanceHeight: 2.0, LookAheadDistance: -1.0, Enabled: false, CheckNavRaycast: true } in Casablanca, { AvoidanceType: 0, AvoidanceInnerRadius: 0.0, AvoidanceOuterRadius: 6.0, AvoidanceHeight: 2.0, LookAheadDistance: -1.0, Enabled: true, CheckNavRaycast: true } in Incom, Walrus.<br/>
		/// </remarks>
		ICoverQueryPathEnemyAvoidanceByTypeData AvoidAI
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InnerZoneScore: 'Float32' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: 0.0 in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		float InnerZoneScore
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OuterZoneScore: 'Float32' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: 0.0 in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		float OuterZoneScore
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NotPassingAvoidanceAreaScore: 'Float32' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: 0.0 in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		float NotPassingAvoidanceAreaScore
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
