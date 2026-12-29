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
	/// helmet_material_settings, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Madden25, Madden26.<br/>
	/// </remarks>
	public interface Ihelmet_material_settings
	{
		/// <remarks>
		/// offsetScaleSpacing: 'helmet_number_offsetScaleSpacing' in Madden25, Madden26.<br/>
		/// Flags: Blittable in Madden25, Madden26.<br/>
		/// Default: { backnumberoffset_scale: { x: 0.0, y: 0.0, z: 1.0, w: 1.0 }, frontnumberoffset_scale: { x: 0.0, y: 0.0, z: 1.0, w: 1.0 }, numberspacing: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, rightAlignSingleDigit: false } in Madden25, { number_spacing_overrides: { backNumberSpacing: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, frontNumberSpacing: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, overrideFrontNumberSpacing: false, overrideBackNumberSpacing: false }, backnumberoffset_scale: { x: 0.0, y: 0.0, z: 1.0, w: 1.0 }, frontnumberoffset_scale: { x: 0.0, y: 0.0, z: 1.0, w: 1.0 }, numberspacing: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, rightAlignSingleDigit: false } in Madden26.<br/>
		/// </remarks>
		Ihelmet_number_offsetScaleSpacing offsetScaleSpacing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// numberRSM: 'LayerCompSurfaceParam' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		ILayerCompSurfaceParam? numberRSM
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HelmetNumberAdjList: 'MixMatchPlayerNumberAdj[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<IMixMatchPlayerNumberAdj> HelmetNumberAdjList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// numberselection: 'Vec2' in Madden25, Madden26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Madden25, Madden26.<br/>
		/// </remarks>
		IVec2 numberselection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// hasBackNumber: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: true in Madden25, Madden26.<br/>
		/// </remarks>
		bool hasBackNumber
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// hasFrontNumber: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: true in Madden25, Madden26.<br/>
		/// </remarks>
		bool hasFrontNumber
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
