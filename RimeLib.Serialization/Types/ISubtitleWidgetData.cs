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
	/// SubtitleWidgetData, declared in Excalibur, Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Roboto.<br/>
	/// </remarks>
	public interface ISubtitleWidgetData :
		IRimeWidgetEntityData,
		IUIWidgetEntityData
	{
		/// <summary>
		/// The type of SubtitleWidgetData.BackingMargin, which differs between games.
		/// </summary>
		/// <remarks>
		/// IVec4: 'Vec4' from Genesis.<br/>
		/// IVec2: 'Vec2' from Roboto.<br/>
		/// </remarks>
		public union BackingMarginUnion(IVec4, IVec2);

		/// <remarks>
		/// Subtitle_Large: 'RimeFontStyle' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IRimeFontStyle? Subtitle_Large
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Subtitle_Medium: 'RimeFontStyle' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IRimeFontStyle? Subtitle_Medium
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ColorCombos: 'SubtitleColorSetup[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<ISubtitleColorSetup> ColorCombos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Subtitle_Small: 'RimeFontStyle' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IRimeFontStyle? Subtitle_Small
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FadeDuration: 'Float32' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: 0.1 in Excalibur, Roboto.<br/>
		/// </remarks>
		float FadeDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BackingAlpha: 'Float32' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: 1.0 in Genesis.<br/>
		/// </remarks>
		float BackingAlpha
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BackingVisible: 'Boolean' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: false in Genesis.<br/>
		/// </remarks>
		bool BackingVisible
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BackingMargin: 'Vec4' in Genesis, 'Vec2' in Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: { x: 3.0, y: 2.0, z: 3.0, w: 2.0 } in Genesis, { x: 5.0, y: 5.0 } in Roboto.<br/>
		/// </remarks>
		BackingMarginUnion BackingMargin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BackingColor: 'Vec3' in Genesis.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Genesis.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Genesis.<br/>
		/// </remarks>
		IVec3 BackingColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
