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
	/// Minimap2DEntityData, declared in Casablanca, Havana, Kingston, MOHW, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Havana, Kingston, MOHW, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IMinimap2DEntityData :
		IEntityData,
		IGameEntityData
	{
		/// <remarks>
		/// Tag: 'CString' in Casablanca, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Flags: LayoutImmutable in Casablanca, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Default: "" in Casablanca, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// </remarks>
		string Tag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Layer: 'UInt32' in Casablanca, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Default: 0 in Casablanca, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// </remarks>
		uint Layer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutputSize: 'UInt32' in Casablanca, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Default: 2048 in Casablanca, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// </remarks>
		uint OutputSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxActiveTiles: 'UInt32' in Casablanca, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Default: 16 in Casablanca, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, 81 in Kingston.<br/>
		/// </remarks>
		uint MaxActiveTiles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Minimap2DTextureAsset: 'Minimap2DTextureAsset' in Casablanca, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Flags: none in Casablanca, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// </remarks>
		IMinimap2DTextureAsset? Minimap2DTextureAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ContourInterval: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 5.0 in Casablanca, Kingston.<br/>
		/// </remarks>
		float ContourInterval
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VectorSmoothingPasses: 'UInt32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 5 in Casablanca, Kingston.<br/>
		/// </remarks>
		uint VectorSmoothingPasses
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Visible: 'Boolean' in Casablanca, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Default: true in Casablanca, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool Visible
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ViewWidthOverride: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 10.0 in Havana.<br/>
		/// </remarks>
		float ViewWidthOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ViewWidthOverridePriority: 'Int32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0 in Havana.<br/>
		/// </remarks>
		int ViewWidthOverridePriority
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MapAlphaOverride: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: -1.0 in Havana.<br/>
		/// </remarks>
		float MapAlphaOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsPatch: 'Boolean' in Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Default: false in Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// </remarks>
		bool IsPatch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseViewWidthOverride: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: false in Havana.<br/>
		/// </remarks>
		bool UseViewWidthOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxActiveTilesBigMap: 'UInt32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 81 in Kingston.<br/>
		/// </remarks>
		uint MaxActiveTilesBigMap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxActiveTilesMinimap: 'UInt32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 17 in Kingston.<br/>
		/// </remarks>
		uint MaxActiveTilesMinimap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InitialiseMinimapCapturePlugin: 'Boolean' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		bool InitialiseMinimapCapturePlugin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImageWidth: 'UInt32' in MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, Venice.<br/>
		/// Default: 2048 in Venice.<br/>
		/// </remarks>
		uint ImageWidth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImageHeight: 'UInt32' in MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, Venice.<br/>
		/// Default: 2048 in Venice.<br/>
		/// </remarks>
		uint ImageHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AntialiasMultiplier: 'UInt32' in MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, Venice.<br/>
		/// Default: 4 in Venice.<br/>
		/// </remarks>
		uint AntialiasMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraTransform: 'Vec3' in MOHW, Venice.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in MOHW, Venice.<br/>
		/// Default: { x: 0.0, y: 5000.0, z: 0.0 } in Venice.<br/>
		/// </remarks>
		IVec3 CameraTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TerrainHeight: 'UInt32' in MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, Venice.<br/>
		/// Default: 62 in Venice.<br/>
		/// </remarks>
		uint TerrainHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Fov: 'UInt32' in MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, Venice.<br/>
		/// Default: 10 in Venice.<br/>
		/// </remarks>
		uint Fov
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Version: 'UInt32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		uint Version
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AreaInLineSegments_Team1A: 'LineSegments' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		ILineSegments AreaInLineSegments_Team1A
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AreaInLineSegments_Team1B: 'LineSegments' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		ILineSegments AreaInLineSegments_Team1B
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AreaInLineSegments_Team1C: 'LineSegments' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		ILineSegments AreaInLineSegments_Team1C
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AreaInLineSegments_Team1D: 'LineSegments' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		ILineSegments AreaInLineSegments_Team1D
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AreaInLineSegments_Team1E: 'LineSegments' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		ILineSegments AreaInLineSegments_Team1E
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AreaInLineSegments_Team2A: 'LineSegments' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		ILineSegments AreaInLineSegments_Team2A
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AreaInLineSegments_Team2B: 'LineSegments' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		ILineSegments AreaInLineSegments_Team2B
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AreaInLineSegments_Team2C: 'LineSegments' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		ILineSegments AreaInLineSegments_Team2C
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AreaInLineSegments_Team2D: 'LineSegments' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		ILineSegments AreaInLineSegments_Team2D
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AreaInLineSegments_Team2E: 'LineSegments' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		ILineSegments AreaInLineSegments_Team2E
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutputResolution: 'UInt32' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2.<br/>
		/// Default: 2048 in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		uint OutputResolution
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
