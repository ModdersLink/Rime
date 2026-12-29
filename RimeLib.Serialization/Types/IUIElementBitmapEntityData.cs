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
	/// UIElementBitmapEntityData, declared in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Talladega, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Talladega, Warsaw.<br/>
	/// </remarks>
	public interface IUIElementBitmapEntityData :
		IUIElementEntityData
	{
		/// <remarks>
		/// UVRect: 'Vec4' in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Talladega, Warsaw.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Talladega, Warsaw.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 1.0, w: 1.0 } in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Talladega, Warsaw.<br/>
		/// </remarks>
		IVec4 UVRect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistanceFieldParams: 'UIElementBitmapDistanceFieldParams' in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Talladega, Warsaw.<br/>
		/// Flags: none in DAI, Havana, Jupiter, PVZGW1, Warsaw, Blittable in PVZGW2, Talladega.<br/>
		/// Default: { OutlineColor: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" }, AlphaThreshold: 0.496, DistanceScale: 5.0, OutlineInner: 0.0, OutlineOuter: 0.0 } in DAI, Havana, Jupiter, PVZGW1, Warsaw, { OutlineColor: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 }, AlphaThreshold: 0.496, DistanceScale: 5.0, OutlineInner: 0.0, OutlineOuter: 0.0 } in PVZGW2, { OutlineColor: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 }, OutlineOuter: 0.0, AlphaThreshold: 0.496, DistanceScale: 5.0, OutlineInner: 0.0 } in Talladega.<br/>
		/// </remarks>
		IUIElementBitmapDistanceFieldParams DistanceFieldParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Style: 'UIElementGenericStyle' in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Talladega, Warsaw.<br/>
		/// Flags: none in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Talladega, Warsaw.<br/>
		/// </remarks>
		IUIElementGenericStyle? Style
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextureId: 'CString' in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Talladega, Warsaw.<br/>
		/// Flags: LayoutImmutable in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Talladega, Warsaw.<br/>
		/// Default: "" in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Talladega, Warsaw.<br/>
		/// </remarks>
		string TextureId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextureIdPropertyName: 'CString' in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Talladega, Warsaw.<br/>
		/// Flags: LayoutImmutable in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Talladega, Warsaw.<br/>
		/// Default: "" in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Talladega, Warsaw.<br/>
		/// </remarks>
		string TextureIdPropertyName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistanceField: 'Boolean' in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Talladega, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Talladega, Warsaw.<br/>
		/// Default: false in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Talladega, Warsaw.<br/>
		/// </remarks>
		bool DistanceField
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlendType: 'UIElementBlendType' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 1 in Havana.<br/>
		/// </remarks>
		UIElementBlendType BlendType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreserveTextureAspectRatio: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: false in Havana.<br/>
		/// </remarks>
		bool PreserveTextureAspectRatio
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SizeScalePropertyName: 'CString' in Warsaw.<br/>
		/// Flags: LayoutImmutable in Warsaw.<br/>
		/// Default: "" in Warsaw.<br/>
		/// </remarks>
		string SizeScalePropertyName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
