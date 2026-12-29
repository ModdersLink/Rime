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
	/// BFUILegacyElementBitmapEntityData, declared in Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Tunguska.<br/>
	/// </remarks>
	public interface IBFUILegacyElementBitmapEntityData :
		IUIElementEntityData
	{
		/// <remarks>
		/// UVRect: 'Vec4' in Tunguska.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Tunguska.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 1.0, w: 1.0 } in Tunguska.<br/>
		/// </remarks>
		IVec4 UVRect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistanceFieldParams: 'UIElementBitmapDistanceFieldParams' in Tunguska.<br/>
		/// Flags: Blittable in Tunguska.<br/>
		/// Default: { OutlineColor: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 }, AlphaThreshold: 0.496, DistanceScale: 5.0, OutlineInner: 0.0, OutlineOuter: 0.0 } in Tunguska.<br/>
		/// </remarks>
		IUIElementBitmapDistanceFieldParams DistanceFieldParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Style: 'BFUILegacyElementGenericStyle' in Tunguska.<br/>
		/// Flags: none in Tunguska.<br/>
		/// </remarks>
		IBFUILegacyElementGenericStyle? Style
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextureId: 'CString' in Tunguska.<br/>
		/// Flags: LayoutImmutable in Tunguska.<br/>
		/// Default: "" in Tunguska.<br/>
		/// </remarks>
		string TextureId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistanceField: 'Boolean' in Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska.<br/>
		/// Default: false in Tunguska.<br/>
		/// </remarks>
		bool DistanceField
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
