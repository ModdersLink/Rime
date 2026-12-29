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
	/// helmet_number_offsetScaleSpacing, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Madden25, Madden26.<br/>
	/// </remarks>
	public interface Ihelmet_number_offsetScaleSpacing
	{
		/// <remarks>
		/// backnumberoffset_scale: 'Vec4' in Madden25, Madden26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 1.0, w: 1.0 } in Madden25, Madden26.<br/>
		/// </remarks>
		IVec4 backnumberoffset_scale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// frontnumberoffset_scale: 'Vec4' in Madden25, Madden26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 1.0, w: 1.0 } in Madden25, Madden26.<br/>
		/// </remarks>
		IVec4 frontnumberoffset_scale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// numberspacing: 'Vec4' in Madden25, Madden26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 } in Madden25, Madden26.<br/>
		/// </remarks>
		IVec4 numberspacing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// rightAlignSingleDigit: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: false in Madden25, Madden26.<br/>
		/// </remarks>
		bool rightAlignSingleDigit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// number_spacing_overrides: 'helmet_number_spacing_overrides' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: { backNumberSpacing: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, frontNumberSpacing: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, overrideFrontNumberSpacing: false, overrideBackNumberSpacing: false } in Madden26.<br/>
		/// </remarks>
		Ihelmet_number_spacing_overrides number_spacing_overrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
