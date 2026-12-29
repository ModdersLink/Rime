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
	/// UIAreaMapData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IUIAreaMapData :
		IAsset
	{
		/// <remarks>
		/// MapOriginOffset: 'Vec3' in Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Morrison.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Morrison.<br/>
		/// </remarks>
		IVec3 MapOriginOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LevelMetadata: 'UIMapLevelInfo' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { Regions: null, VisibilityTable: { Entries: null }, Lines: null, BackgroundMeshId: 0 } in Morrison.<br/>
		/// </remarks>
		IUIMapLevelInfo LevelMetadata
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PathAppearance: 'UIMapPlayerPathAppearance' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IUIMapPlayerPathAppearance? PathAppearance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LevelData: 'ResourceRef' in Morrison.<br/>
		/// Flags: LayoutImmutable in Morrison.<br/>
		/// </remarks>
		ResourceRef LevelData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MapFloorTextures: 'UIMapFloorTexture[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IUIMapFloorTexture> MapFloorTextures
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MapWorldSize: 'Vec2' in Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Morrison.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Morrison.<br/>
		/// </remarks>
		IVec2 MapWorldSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShapesChecksum: 'UInt32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		uint ShapesChecksum
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxPathLength: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0.255 in Morrison.<br/>
		/// </remarks>
		float MaxPathLength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalMapBaseZoom: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 1.0 in Morrison.<br/>
		/// </remarks>
		float LocalMapBaseZoom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EcoMapId: 'UInt32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		uint EcoMapId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinimapBaseZoom: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0.8 in Morrison.<br/>
		/// </remarks>
		float MinimapBaseZoom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistanceThreshold: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0.006 in Morrison.<br/>
		/// </remarks>
		float DistanceThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
