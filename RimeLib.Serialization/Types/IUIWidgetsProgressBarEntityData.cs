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
	/// UIWidgetsProgressBarEntityData, declared in Contact, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, Morrison.<br/>
	/// </remarks>
	public interface IUIWidgetsProgressBarEntityData :
		IUIWidgetsElementEntityData
	{
		/// <summary>
		/// The type of UIWidgetsProgressBarEntityData.FillColor, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUIElementColor: 'UIElementColor' from Contact.<br/>
		/// IVec3: 'Vec3' from Morrison.<br/>
		/// </remarks>
		public union FillColorUnion(IUIElementColor, IVec3);

		/// <summary>
		/// The type of UIWidgetsProgressBarEntityData.Background, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUIWidgetsAppearance?: 'UIWidgetsAppearance' from Contact.<br/>
		/// IRimeFillStyle?: 'RimeFillStyle' from Morrison.<br/>
		/// </remarks>
		public union BackgroundUnion(IUIWidgetsAppearance?, IRimeFillStyle?);

		/// <summary>
		/// The type of UIWidgetsProgressBarEntityData.Foreground, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUIWidgetsAppearance?: 'UIWidgetsAppearance' from Contact.<br/>
		/// IRimeFillStyle?: 'RimeFillStyle' from Morrison.<br/>
		/// </remarks>
		public union ForegroundUnion(IUIWidgetsAppearance?, IRimeFillStyle?);

		/// <summary>
		/// The type of UIWidgetsProgressBarEntityData.Fill, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUIWidgetsAppearance?: 'UIWidgetsAppearance' from Contact.<br/>
		/// IRimeFillStyle?: 'RimeFillStyle' from Morrison.<br/>
		/// </remarks>
		public union FillUnion(IUIWidgetsAppearance?, IRimeFillStyle?);

		/// <remarks>
		/// FillColor: 'UIElementColor' in Contact, 'Vec3' in Morrison.<br/>
		/// Flags: Blittable in Contact, Blittable | Homogeneous | LayoutImmutable in Morrison.<br/>
		/// Default: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 } in Contact, { x: 0.0, y: 0.0, z: 0.0 } in Morrison.<br/>
		/// </remarks>
		FillColorUnion FillColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FillColorOverride: 'Vec4' in Contact.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Contact.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 } in Contact.<br/>
		/// </remarks>
		IVec4 FillColorOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Animation: 'UIWidgetsInterpolation' in Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Morrison.<br/>
		/// Default: 0 in Contact, Morrison.<br/>
		/// </remarks>
		UIWidgetsInterpolation Animation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimationTime: 'Float32' in Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Morrison.<br/>
		/// Default: 0.0 in Contact, Morrison.<br/>
		/// </remarks>
		float AnimationTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FillDirection: 'UIWidgetsProgressBarFillDirection' in Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Morrison.<br/>
		/// Default: 0 in Contact, Morrison.<br/>
		/// </remarks>
		UIWidgetsProgressBarFillDirection FillDirection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Background: 'UIWidgetsAppearance' in Contact, 'RimeFillStyle' in Morrison.<br/>
		/// Flags: none in Contact, Morrison.<br/>
		/// </remarks>
		BackgroundUnion Background
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Foreground: 'UIWidgetsAppearance' in Contact, 'RimeFillStyle' in Morrison.<br/>
		/// Flags: none in Contact, Morrison.<br/>
		/// </remarks>
		ForegroundUnion Foreground
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Fill: 'UIWidgetsAppearance' in Contact, 'RimeFillStyle' in Morrison.<br/>
		/// Flags: none in Contact, Morrison.<br/>
		/// </remarks>
		FillUnion Fill
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FillBehavior: 'UIWidgetsProgressBarFillBehavior' in Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Morrison.<br/>
		/// Default: 0 in Contact, Morrison.<br/>
		/// </remarks>
		UIWidgetsProgressBarFillBehavior FillBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxValue: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 1.0 in Contact.<br/>
		/// </remarks>
		float MaxValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaximumValue: 'Float32' in Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Morrison.<br/>
		/// Default: 1.0 in Contact, Morrison.<br/>
		/// </remarks>
		float MaximumValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinValue: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0.0 in Contact.<br/>
		/// </remarks>
		float MinValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinimumValue: 'Float32' in Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Morrison.<br/>
		/// Default: 0.0 in Contact, Morrison.<br/>
		/// </remarks>
		float MinimumValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartValue: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0.0 in Contact.<br/>
		/// </remarks>
		float StartValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrentValue: 'Float32' in Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Morrison.<br/>
		/// Default: 0.0 in Contact, Morrison.<br/>
		/// </remarks>
		float CurrentValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisplayOffsetIn: 'Float32' in Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Morrison.<br/>
		/// Default: 0.0 in Contact, Morrison.<br/>
		/// </remarks>
		float DisplayOffsetIn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SolidColorFill: 'Boolean' in Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Morrison.<br/>
		/// Default: false in Contact, Morrison.<br/>
		/// </remarks>
		bool SolidColorFill
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AntiAliasFill: 'Boolean' in Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Morrison.<br/>
		/// Default: false in Contact, Morrison.<br/>
		/// </remarks>
		bool AntiAliasFill
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FillColorValue: 'ColorListValue' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { RawColor: { x: 1.0, y: 1.0, z: 1.0 }, AccessibleAsset: null, SelectedColorId: "", Asset: null } in Morrison.<br/>
		/// </remarks>
		IColorListValue FillColorValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinNonZeroDisplayPercent: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0.0 in Morrison.<br/>
		/// </remarks>
		float MinNonZeroDisplayPercent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForegroundAlpha: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 1.0 in Morrison.<br/>
		/// </remarks>
		float ForegroundAlpha
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SegmentGap: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 2.0 in Morrison.<br/>
		/// </remarks>
		float SegmentGap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SegmentCount: 'Int32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 1 in Morrison.<br/>
		/// </remarks>
		int SegmentCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinimumSegmentSize: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 1.0 in Morrison.<br/>
		/// </remarks>
		float MinimumSegmentSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FillAlpha: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 1.0 in Morrison.<br/>
		/// </remarks>
		float FillAlpha
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BackgroundAlpha: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 1.0 in Morrison.<br/>
		/// </remarks>
		float BackgroundAlpha
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WholeSegmentsOnly: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool WholeSegmentsOnly
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawForegroundPerSegment: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool DrawForegroundPerSegment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawBackgroundPerSegment: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool DrawBackgroundPerSegment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
