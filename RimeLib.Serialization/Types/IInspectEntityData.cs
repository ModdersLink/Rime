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
	/// InspectEntityData, declared in Casablanca, DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IInspectEntityData :
		IEntityData,
		IGameComponentEntityData,
		IGameEntityData
	{
		/// <remarks>
		/// Cameras: 'TargetCameraData[]' in Casablanca, DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: none in Casablanca, DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		IList<ITargetCameraData?> Cameras
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CenterOffset: 'Vec3' in Casablanca, DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Casablanca, DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		IVec3 CenterOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ViewPoints: 'InspectViewPointData[]' in Casablanca, DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: none in Casablanca, DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		IList<IInspectViewPointData> ViewPoints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinLookAtHeight: 'Float32' in Casablanca, DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: 1.0 in Casablanca, DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float MinLookAtHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxLookAtHeight: 'Float32' in Casablanca, DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: 1.0 in Casablanca, DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float MaxLookAtHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinDistance: 'Float32' in Casablanca, DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: 1.0 in Casablanca, DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float MinDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxDistance: 'Float32' in Casablanca, DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: 3.0 in Casablanca, DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float MaxDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZoomScrollSpeed: 'Float32' in Casablanca, DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: 0.1 in Casablanca, DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float ZoomScrollSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZoomScrollAcceleration: 'Float32' in Casablanca, DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: 2.0 in Casablanca, DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float ZoomScrollAcceleration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimationSignal: 'AntRef' in Casablanca, DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable in Casablanca, DAI, Havana, PVZGW1, Tunguska, Warsaw, none in Venice.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, DAI, Havana, PVZGW1, Tunguska, Warsaw, { AssetId: -1 } in Venice.<br/>
		/// </remarks>
		IAntRef AnimationSignal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UIName: 'CString' in Casablanca, DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: LayoutImmutable in Casablanca, DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: "" in Casablanca, DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		string UIName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
