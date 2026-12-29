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
	/// AutoPlayerFollowObjectiveEntityData, declared in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Kingston, Morrison, PVZGW3, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
	/// </remarks>
	public interface IAutoPlayerFollowObjectiveEntityData :
		IAutoPlayerObjectiveEntityData
	{
		/// <summary>
		/// The type of AutoPlayerFollowObjectiveEntityData.FollowTargetPlayerID, which differs between games.
		/// </summary>
		/// <remarks>
		/// uint: 'UInt32' from Beyond, Kingston, Morrison, PVZGW3.<br/>
		/// int: 'Int32' from Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		public union FollowTargetPlayerIDUnion(uint, int);

		/// <remarks>
		/// FollowUntilPosition: 'Vec3' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Beyond, Casablanca, Dingo, Incom, Morrison, PVZGW3, Walrus, { X: 0.0, Y: 0.0, Z: 0.0 } in Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		IVec3 FollowUntilPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FollowTargetPlayerID: 'UInt32' in Beyond, Kingston, Morrison, PVZGW3, 'Int32' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Kingston, Morrison, PVZGW3, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 0 in Beyond, Kingston, Morrison, PVZGW3, -1 in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		FollowTargetPlayerIDUnion FollowTargetPlayerID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FollowUntilPositionToleranceMeters: 'Float32' in Beyond, Casablanca, Dingo_1.0.32.5, Glacier, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus, Blittable in Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 5.0 in Beyond, Casablanca, Dingo_1.0.32.5, Glacier, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float FollowUntilPositionToleranceMeters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FollowTimeoutSeconds: 'Float32' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: -1.0 in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float FollowTimeoutSeconds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FollowPositionRadius: 'Float32' in Beyond, Casablanca, Dingo_1.0.32.5, Glacier, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus, Blittable in Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 5.0 in Beyond, Casablanca, Dingo_1.0.32.5, Glacier, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		float FollowPositionRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActivelyPatrolFollowPlayerPosition: 'Boolean' in Beyond, Casablanca, Dingo_1.0.32.5, Glacier, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus, Blittable in Dingo_1.0.32.5, Glacier.<br/>
		/// Default: false in Beyond, Casablanca, Dingo_1.0.32.5, Glacier, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool ActivelyPatrolFollowPlayerPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseBreadCrumbsPathFollowing: 'Boolean' in Beyond, Casablanca, Dingo_1.0.32.5, Glacier, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Incom, Kingston, Morrison, PVZGW3, Walrus, Blittable in Dingo_1.0.32.5, Glacier.<br/>
		/// Default: false in Beyond, Casablanca, Dingo_1.0.32.5, Glacier, Incom, Kingston, Morrison, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool UseBreadCrumbsPathFollowing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FollowTargetPlayer: 'QueryEntityResult' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, Walrus.<br/>
		/// Default: { QueryEntityResultUniquID: 0, Unused: 0 } in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		IQueryEntityResult FollowTargetPlayer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xab927b8d: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 5.0 in Dingo.<br/>
		/// </remarks>
		float _field_0xab927b8d
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xa8ef123c: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 5.0 in Dingo.<br/>
		/// </remarks>
		float _field_0xa8ef123c
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x6650fc7f: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x6650fc7f
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x4c25b047: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x4c25b047
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
