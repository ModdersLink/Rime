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
	/// TextStyle, declared in FC25, FC26, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Madden25, Madden26.<br/>
	/// </remarks>
	public interface ITextStyle :
		IAsset
	{
		/// <remarks>
		/// HighLightColor: 'Vec3' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in FC25, FC26, Madden25.<br/>
		/// </remarks>
		IVec3 HighLightColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EffectBaseColor: 'Vec3' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in FC25, FC26, Madden25.<br/>
		/// </remarks>
		IVec3 EffectBaseColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ColorBackground: 'Vec3' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in FC25, FC26, Madden25.<br/>
		/// </remarks>
		IVec3 ColorBackground
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EffectColor: 'Vec3' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in FC25, FC26, Madden25.<br/>
		/// </remarks>
		IVec3 EffectColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Color: 'Vec3' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0 } in FC25, FC26, Madden25.<br/>
		/// </remarks>
		IVec3 Color
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Fonts: 'TrueTypeFontInfo[]' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		IList<ITrueTypeFontInfo> Fonts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Justify: 'TextJustify' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Madden25.<br/>
		/// </remarks>
		TextJustify Justify
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Wrap: 'TextWrap' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 4 in FC25, FC26, Madden25.<br/>
		/// </remarks>
		TextWrap Wrap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// weight: 'Float32' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 400.0 in FC25, FC26, Madden25.<br/>
		/// </remarks>
		float weight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VerticalAlignment: 'TextVerticalAlignment' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 1 in FC25, FC26, Madden25.<br/>
		/// </remarks>
		TextVerticalAlignment VerticalAlignment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WordSpacing: 'Float32' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 0.0 in FC25, FC26, Madden25.<br/>
		/// </remarks>
		float WordSpacing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Stretch: 'Float32' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 1.0 in FC25, FC26, Madden25.<br/>
		/// </remarks>
		float Stretch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LetterSpacing: 'Float32' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 0.0 in FC25, FC26, Madden25.<br/>
		/// </remarks>
		float LetterSpacing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// size: 'Int32' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 20 in FC25, FC26, Madden25.<br/>
		/// </remarks>
		int size
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EffectY: 'Float32' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 0.0 in FC25, FC26, Madden25.<br/>
		/// </remarks>
		float EffectY
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EffectX: 'Float32' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 0.0 in FC25, FC26, Madden25.<br/>
		/// </remarks>
		float EffectX
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DecorationFlag1: 'TextDecorationFlags' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Madden25.<br/>
		/// </remarks>
		TextDecorationFlags DecorationFlag1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HorizontalAlignment: 'TextHorizontalAlignment' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 1 in FC25, FC26, Madden25.<br/>
		/// </remarks>
		TextHorizontalAlignment HorizontalAlignment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Effect: 'TextEffect' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Madden25.<br/>
		/// </remarks>
		TextEffect Effect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Orientation: 'TextOrientation' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Madden25.<br/>
		/// </remarks>
		TextOrientation Orientation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Direction: 'TextDirection' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Madden25.<br/>
		/// </remarks>
		TextDirection Direction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LineSpacing: 'Float32' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 0.0 in FC25, FC26, Madden25.<br/>
		/// </remarks>
		float LineSpacing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DecorationFlag0: 'TextDecorationFlags' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Madden25.<br/>
		/// </remarks>
		TextDecorationFlags DecorationFlag0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Smooth: 'TextSmooth' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 1 in FC25, FC26, Madden25.<br/>
		/// </remarks>
		TextSmooth Smooth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverFlow: 'TextOverflow' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Madden25.<br/>
		/// </remarks>
		TextOverflow OverFlow
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
