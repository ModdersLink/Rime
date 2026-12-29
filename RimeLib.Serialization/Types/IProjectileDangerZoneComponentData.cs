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
	/// ProjectileDangerZoneComponentData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IProjectileDangerZoneComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// Offset: 'Vec3' in Contact.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Contact.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Contact.<br/>
		/// </remarks>
		IVec3 Offset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Shape: 'DangerZoneShapeData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IDangerZoneShapeData? Shape
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ObstacleData: 'ObstacleDat' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IObstacleDat? ObstacleData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ObstacleTransformRefreshRate: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0.5 in Contact.<br/>
		/// </remarks>
		float ObstacleTransformRefreshRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoUpdate: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool AutoUpdate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
