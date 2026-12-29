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
	/// BFUIMinimapLevelConfig, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier.<br/>
	/// </remarks>
	public interface IBFUIMinimapLevelConfig
	{
		/// <remarks>
		/// shading: 'ShadingSettings' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { ElevationSettings: { ElevationContoursSettings: { _field_0xd6ce5119: { OpaqueColor: { RawColor: { X: 1.0, Y: 1.0, Z: 1.0 }, SelectedColorId: "", Asset: null, AccessibleAsset: null }, Alpha: 1.0 }, ElevationContoursColor: { OpaqueColor: { RawColor: { X: 1.0, Y: 1.0, Z: 1.0 }, SelectedColorId: "", Asset: null, AccessibleAsset: null }, Alpha: 1.0 }, ElevationMin: 0.0, ElevationStep: 1.5, _field_0xa110c29a: 5.0, ElevationMax: 100.0, _field_0xfbceffe6: 0.25 }, MountainsSettings: { MountainsThresholdAnchor: 2, MountainsThreshold: 200.0, MountainBeltThickness: 50.0 } }, LightingSettings: { SunColor: { X: 1.0, Y: 1.0, Z: 1.0 }, LightingComponentsTrees: { Specular: 0.2, _field_0x66f4d5ff: 0.2, Ambient: 0.2, Diffuse: 0.8 }, LightingComponentsWater: { Specular: 0.2, _field_0x66f4d5ff: 0.2, Ambient: 0.2, Diffuse: 0.8 }, LightingComponentsRoads: { Specular: 0.2, _field_0x66f4d5ff: 0.2, Ambient: 0.2, Diffuse: 0.8 }, LightingComponentsBuildings: { Specular: 0.2, _field_0x66f4d5ff: 0.2, Ambient: 0.2, Diffuse: 0.8 }, LightingComponentsTerrain: { Specular: 0.2, _field_0x66f4d5ff: 0.2, Ambient: 0.2, Diffuse: 0.8 } }, _field_0x04b80ab4: { OpaqueColor: { RawColor: { X: 0.05, Y: 0.08, Z: 0.1 }, SelectedColorId: "", Asset: null, AccessibleAsset: null }, Alpha: 1.0 }, _field_0x9b252344: { OpaqueColor: { RawColor: { X: 0.0129, Y: 0.0193, Z: 0.0251 }, SelectedColorId: "", Asset: null, AccessibleAsset: null }, Alpha: 1.0 }, DeepWaterColor: { OpaqueColor: { RawColor: { X: 0.0215, Y: 0.1627, Z: 0.1705 }, SelectedColorId: "", Asset: null, AccessibleAsset: null }, Alpha: 1.0 }, VehiclesColor: { OpaqueColor: { RawColor: { X: 0.5, Y: 0.5, Z: 0.6 }, SelectedColorId: "", Asset: null, AccessibleAsset: null }, Alpha: 1.0 }, TerrainColor: { OpaqueColor: { RawColor: { X: 0.4232, Y: 0.5271, Z: 0.6038 }, SelectedColorId: "", Asset: null, AccessibleAsset: null }, Alpha: 0.03 }, EdgesColor: { OpaqueColor: { RawColor: { X: 1.0, Y: 1.0, Z: 1.0 }, SelectedColorId: "", Asset: null, AccessibleAsset: null }, Alpha: 0.2 }, ShallowWaterColor: { OpaqueColor: { RawColor: { X: 0.5176, Y: 1.0, Z: 1.0 }, SelectedColorId: "", Asset: null, AccessibleAsset: null }, Alpha: 1.0 }, RoadsColor: { OpaqueColor: { RawColor: { X: 0.5, Y: 0.5, Z: 0.6 }, SelectedColorId: "", Asset: null, AccessibleAsset: null }, Alpha: 1.0 }, _field_0x429bc85f: { OpaqueColor: { RawColor: { X: 0.5, Y: 0.5, Z: 0.6 }, SelectedColorId: "", Asset: null, AccessibleAsset: null }, Alpha: 1.0 }, _field_0xf3897bac: { OpaqueColor: { RawColor: { X: 0.02, Y: 0.046, Z: 0.07 }, SelectedColorId: "", Asset: null, AccessibleAsset: null }, Alpha: 1.0 }, _field_0x5dbc5301: { OpaqueColor: { RawColor: { X: 0.0, Y: 0.894, Z: 0.251 }, SelectedColorId: "", Asset: null, AccessibleAsset: null }, Alpha: 1.0 }, OverlayDrawPhase: 1, GradientHeightThreshold: 10.0, DeepWaterThreshold: 15.0, ShadowBias: 0.0001 } in Glacier.<br/>
		/// </remarks>
		IShadingSettings shading
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraRotation: 'Vec3' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { X: 0.0, Y: 0.0, Z: 90.0 } in Glacier.<br/>
		/// </remarks>
		IVec3 CameraRotation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraPosition: 'Vec3' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { X: 0.0, Y: 800.0, Z: 0.0 } in Glacier.<br/>
		/// </remarks>
		IVec3 CameraPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LevelName: 'CString' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: "" in Glacier.<br/>
		/// </remarks>
		string LevelName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TerrainMesh: 'MinimapMeshAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IMinimapMeshAsset? TerrainMesh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BuildingsMesh: 'MinimapMeshAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IMinimapMeshAsset? BuildingsMesh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraBaseHeight: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.0 in Glacier.<br/>
		/// </remarks>
		float CameraBaseHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x3991d43b: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 550.0 in Glacier.<br/>
		/// </remarks>
		float _field_0x3991d43b
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xc5a8c56e: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 800.0 in Glacier.<br/>
		/// </remarks>
		float _field_0xc5a8c56e
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraMaxHeight: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 400.0 in Glacier.<br/>
		/// </remarks>
		float CameraMaxHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
