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
	/// WrapLayerManagementEntityData, declared in Excalibur, Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Roboto.<br/>
	/// </remarks>
	public interface IWrapLayerManagementEntityData :
		IModifyDecalsInterfaceEntityData,
		IEntityData
	{
		/// <remarks>
		/// SelectionUIData: 'SelectionUILayerData' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Roboto.<br/>
		/// Default: { DecalColor: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 }, SwatchPack: null, BracketSwatchIndex: 1, GhostDecalAlpha: 0.5, ArrowGnomon2SwatchIndex: 0, GnomonMinimumVisibleScale: 0.02, RegionOverlaySwatchIndex: 1, DecalScale: 0.005, ArrowGnomonSwatchIndex: 0 } in Excalibur, { DecalColor: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 }, SwatchPack: null, DecalScale: 0.005, GhostDecalAlpha: 0.5, GnomonMinimumVisibleScale: 0.02, ArrowGnomonSwatchIndex: 0, ArrowGnomon2SwatchIndex: 0, BracketSwatchIndex: 1, RegionOverlaySwatchIndex: 1 } in Genesis, { DecalColor: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 }, SwatchPack: null, ArrowGnomon2SwatchIndex: 0, ArrowGnomonSwatchIndex: 0, DecalScale: 0.005, GnomonMinimumVisibleScale: 0.02, RegionOverlaySwatchIndex: 1, GhostDecalAlpha: 0.5, BracketSwatchIndex: 1 } in Roboto.<br/>
		/// </remarks>
		ISelectionUILayerData SelectionUIData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RegionOverlayTintColor: 'Vec4' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 } in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		IVec4 RegionOverlayTintColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultDecalColor: 'Vec3' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.8 } in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		IVec3 DefaultDecalColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RegionModifiers: 'WrapTransformRegionModifiers[]' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		IList<IWrapTransformRegionModifiers> RegionModifiers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RegionIndex: 'Int32' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: 0 in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		int RegionIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrentLayerAlpha: 'Float32' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: 1.0 in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		float CurrentLayerAlpha
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
