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
	/// UITextCommandConfig, declared in Incom, PVZGW3, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Incom, PVZGW3, Walrus.<br/>
	/// </remarks>
	public interface IUITextCommandConfig
	{
		/// <summary>
		/// The type of UITextCommandConfig.FontEffect, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUIElementFontEffectBaseAsset?: 'UIElementFontEffectBaseAsset' from Incom, Walrus.<br/>
		/// IRimeFontEffectBase?: 'RimeFontEffectBase' from PVZGW3.<br/>
		/// </remarks>
		public union FontEffectUnion(IUIElementFontEffectBaseAsset?, IRimeFontEffectBase?);

		/// <summary>
		/// The type of UITextCommandConfig.FontStyle, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUIElementFontStyleBaseAsset?: 'UIElementFontStyleBaseAsset' from Incom, Walrus.<br/>
		/// IRimeFontStyleBase?: 'RimeFontStyleBase' from PVZGW3.<br/>
		/// </remarks>
		public union FontStyleUnion(IUIElementFontStyleBaseAsset?, IRimeFontStyleBase?);

		/// <remarks>
		/// FontColor: 'Vec3' in Incom, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Incom, Walrus.<br/>
		/// </remarks>
		IVec3 FontColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FontEffect: 'UIElementFontEffectBaseAsset' in Incom, Walrus, 'RimeFontEffectBase' in PVZGW3.<br/>
		/// Flags: none in Incom, PVZGW3, Walrus.<br/>
		/// </remarks>
		FontEffectUnion FontEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FontStyle: 'UIElementFontStyleBaseAsset' in Incom, Walrus, 'RimeFontStyleBase' in PVZGW3.<br/>
		/// Flags: none in Incom, PVZGW3, Walrus.<br/>
		/// </remarks>
		FontStyleUnion FontStyle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverflowPolicy: 'UITextOverflowPolicy' in Incom, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, PVZGW3, Walrus.<br/>
		/// Default: 0 in Incom, PVZGW3, Walrus.<br/>
		/// </remarks>
		UITextOverflowPolicy OverflowPolicy
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VerticalAlignment: 'UITextVerticalAlignment' in Incom, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, PVZGW3, Walrus.<br/>
		/// Default: 0 in Incom, PVZGW3, Walrus.<br/>
		/// </remarks>
		UITextVerticalAlignment VerticalAlignment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HorizontalAlignment: 'UITextHorizontalAlignment' in Incom, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, PVZGW3, Walrus.<br/>
		/// Default: 0 in Incom, PVZGW3, Walrus.<br/>
		/// </remarks>
		UITextHorizontalAlignment HorizontalAlignment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RowSpacing: 'Float32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 0.0 in Incom, Walrus.<br/>
		/// </remarks>
		float RowSpacing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WordWrap: 'Boolean' in Incom, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, PVZGW3, Walrus.<br/>
		/// Default: false in Incom, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool WordWrap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UsePixelSnap: 'Boolean' in Incom, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, PVZGW3, Walrus.<br/>
		/// Default: true in Incom, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool UsePixelSnap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StoreContent: 'Boolean' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: false in Incom, Walrus.<br/>
		/// </remarks>
		bool StoreContent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
