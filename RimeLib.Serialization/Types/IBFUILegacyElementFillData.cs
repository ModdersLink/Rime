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
	/// BFUILegacyElementFillData, declared in Casablanca, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Tunguska.<br/>
	/// </remarks>
	public interface IBFUILegacyElementFillData :
		IAsset
	{
		/// <remarks>
		/// BackgroundAntiAliasingWidth: 'Float32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 1.0 in Casablanca, Tunguska.<br/>
		/// </remarks>
		float BackgroundAntiAliasingWidth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BackgroundColor: 'UIElementColor' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Tunguska.<br/>
		/// Default: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 } in Casablanca, Tunguska.<br/>
		/// </remarks>
		IUIElementColor BackgroundColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BackgroundGradient: 'UIElementGradient' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Tunguska.<br/>
		/// Default: { TopLeftColor: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 }, TopRightColor: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 }, BottomLeftColor: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 }, BottomRightColor: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 } } in Casablanca, Tunguska.<br/>
		/// </remarks>
		IUIElementGradient BackgroundGradient
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutlineColor: 'UIElementColor' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Tunguska.<br/>
		/// Default: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 } in Casablanca, Tunguska.<br/>
		/// </remarks>
		IUIElementColor OutlineColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutlineGradient: 'UIElementGradient' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Tunguska.<br/>
		/// Default: { TopLeftColor: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 }, TopRightColor: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 }, BottomLeftColor: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 }, BottomRightColor: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 } } in Casablanca, Tunguska.<br/>
		/// </remarks>
		IUIElementGradient OutlineGradient
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutlineAntiAliasingWidth: 'Float32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 1.0 in Casablanca, Tunguska.<br/>
		/// </remarks>
		float OutlineAntiAliasingWidth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BackgroundBlendMode: 'UIBlendMode' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 1 in Casablanca, Tunguska.<br/>
		/// </remarks>
		UIBlendMode BackgroundBlendMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutlineBlendMode: 'UIBlendMode' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 1 in Casablanca, Tunguska.<br/>
		/// </remarks>
		UIBlendMode OutlineBlendMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextureId: 'CString' in Casablanca, Tunguska.<br/>
		/// Flags: LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: "" in Casablanca, Tunguska.<br/>
		/// </remarks>
		string TextureId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Slice9Fill: 'BFUILegacyElementSlice9FillData' in Casablanca, Tunguska.<br/>
		/// Flags: none in Casablanca, Tunguska.<br/>
		/// </remarks>
		IBFUILegacyElementSlice9FillData? Slice9Fill
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawBackground: 'Boolean' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: true in Casablanca, Tunguska.<br/>
		/// </remarks>
		bool DrawBackground
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseBackgroundGradient: 'Boolean' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: false in Casablanca, Tunguska.<br/>
		/// </remarks>
		bool UseBackgroundGradient
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseBackgroundAntiAliasing: 'Boolean' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: false in Casablanca, Tunguska.<br/>
		/// </remarks>
		bool UseBackgroundAntiAliasing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawOutline: 'Boolean' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: true in Casablanca, Tunguska.<br/>
		/// </remarks>
		bool DrawOutline
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseOutlineGradient: 'Boolean' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: false in Casablanca, Tunguska.<br/>
		/// </remarks>
		bool UseOutlineGradient
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseOutlineAntiAliasing: 'Boolean' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: false in Casablanca, Tunguska.<br/>
		/// </remarks>
		bool UseOutlineAntiAliasing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
