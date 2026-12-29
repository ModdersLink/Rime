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
	/// ProjectPositionToNavMeshData, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IProjectPositionToNavMeshData :
		IEntityData
	{
		/// <summary>
		/// The type of ProjectPositionToNavMeshData.Layer, which differs between games.
		/// </summary>
		/// <remarks>
		/// uint: 'UInt32' from Glacier.<br/>
		/// AIToolsPathfindingLayer: 'AIToolsPathfindingLayer' from Kingston.<br/>
		/// </remarks>
		public union LayerUnion(uint, AIToolsPathfindingLayer);

		/// <remarks>
		/// TargetTransform: 'LinearTransform' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | Homogeneous | LayoutImmutable in Kingston.<br/>
		/// Default: { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } } in Glacier, Kingston.<br/>
		/// </remarks>
		ILinearTransform TargetTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Origin: 'Vec3' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | Homogeneous | LayoutImmutable in Kingston.<br/>
		/// Default: { X: 0.0, Y: 0.0, Z: 0.0 } in Glacier, Kingston.<br/>
		/// </remarks>
		IVec3 Origin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Target: 'Vec3' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | Homogeneous | LayoutImmutable in Kingston.<br/>
		/// Default: { X: 0.0, Y: 0.0, Z: 0.0 } in Glacier, Kingston.<br/>
		/// </remarks>
		IVec3 Target
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TeamData: 'AINavigationTeamDataAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IAINavigationTeamDataAsset? TeamData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LinkUsageFlagsMask: 'UInt32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 4294967295 in Glacier, Kingston.<br/>
		/// </remarks>
		uint LinkUsageFlagsMask
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Team: 'TeamId' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Glacier, Kingston.<br/>
		/// </remarks>
		TeamId Team
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AreaIdMask: 'UInt32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 4294967295 in Glacier.<br/>
		/// </remarks>
		uint AreaIdMask
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AreaUsageFlagsMask: 'UInt32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 4294967295 in Glacier, Kingston.<br/>
		/// </remarks>
		uint AreaUsageFlagsMask
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxRadius: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 50.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float MaxRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Layer: 'UInt32' in Glacier, 'AIToolsPathfindingLayer' in Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Glacier, Kingston.<br/>
		/// </remarks>
		LayerUnion Layer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnlyReachable: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool OnlyReachable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ObstacleFlagsMask: 'UInt32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 4294967295 in Kingston.<br/>
		/// </remarks>
		uint ObstacleFlagsMask
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
