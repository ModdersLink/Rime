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
	/// RopeEntityData, declared in Incom, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IRopeEntityData :
		IEntityData
	{
		/// <remarks>
		/// RopeData: 'StaticRopeData' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Incom, Walrus, Blittable in Whiteshark.<br/>
		/// Default: { NodeCount: 100, SpringFactor: 200.0, SpringDampeningFactor: 10.0, WindFrictionFactor: 0.05, CollisionFrictionFactor: 0.01, IdealSpringLength: 1.0, MaxSpringLength: 6.0, ReleaseRopeElementLength: 2.0, GravityFactor: 0.3, FirstAttachIndexStart: 98, FirstAttachIndexEnd: 50, SecondAttachIndexStart: 99, SecondAttachIndexEnd: 99, FirstSkinnedJointIndex: 6, UseStickyColliders: true, EnablePointCollision: true, EnableBetweenPointCollision: false } in Incom, Walrus, { NodeCount: 100, SpringFactor: 400.0, SpringDampeningFactor: 400.0, WindFrictionFactor: 0.05, CollisionFrictionFactor: 0.01, IdealSpringLength: 1.0, MaxSpringLength: 6.0, ReleaseRopeElementLength: 3.0, GravityFactor: 0.3, FirstAttachIndexStart: 0, FirstAttachIndexEnd: 50, SecondAttachIndexStart: 99, SecondAttachIndexEnd: 99, FirstSkinnedJointIndex: 6, UseStickyColliders: true, EnablePointCollision: true, EnableBetweenPointCollision: false } in Whiteshark.<br/>
		/// </remarks>
		IStaticRopeData RopeData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RopeModel: 'ObjectBlueprint' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: none in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		IObjectBlueprint? RopeModel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartAttachPoint: 'Vec3' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		IVec3 StartAttachPoint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EndAttachPoint: 'Vec3' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		IVec3 EndAttachPoint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Skeleton: 'SkeletonAsset' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: none in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		ISkeletonAsset? Skeleton
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Realm: 'Realm' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: 0 in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableSimulation: 'Boolean' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: false in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool EnableSimulation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableMesh: 'Boolean' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: false in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool EnableMesh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
