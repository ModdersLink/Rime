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
	/// MapWaypointRouteProviderEntityData, declared in Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Roboto.<br/>
	/// </remarks>
	public interface IMapWaypointRouteProviderEntityData :
		IMapRouteProviderEntityData
	{
		/// <remarks>
		/// PlayerVehicleTransform: 'LinearTransform' in Genesis.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Genesis.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Genesis.<br/>
		/// </remarks>
		ILinearTransform PlayerVehicleTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawMode: 'RouteDrawMode' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: 0 in Genesis.<br/>
		/// </remarks>
		RouteDrawMode DrawMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NumberToDraw: 'Int32' in Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 2 in Genesis, Roboto.<br/>
		/// </remarks>
		int NumberToDraw
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LaneLayer: 'LaneLayer' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: 1 in Genesis.<br/>
		/// </remarks>
		LaneLayer LaneLayer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartLocationKey: 'GameplayInfoLocationKeyAsset' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IGameplayInfoLocationKeyAsset? StartLocationKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CheckpointsKey: 'GameplayInfoCheckpointsKeyAsset' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IGameplayInfoCheckpointsKeyAsset? CheckpointsKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SplinesKey: 'GameplayInfoSplinesKeyAsset' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IGameplayInfoSplinesKeyAsset? SplinesKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RoadLayer: 'RoadLayer' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: 1 in Roboto.<br/>
		/// </remarks>
		RoadLayer RoadLayer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnlyDrawCurrentLap: 'Boolean' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: false in Roboto.<br/>
		/// </remarks>
		bool OnlyDrawCurrentLap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
