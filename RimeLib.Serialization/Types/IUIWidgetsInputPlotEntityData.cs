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
	/// UIWidgetsInputPlotEntityData, declared in Contact, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, Morrison.<br/>
	/// </remarks>
	public interface IUIWidgetsInputPlotEntityData :
		IUIWidgetsElementEntityData
	{
		/// <summary>
		/// The type of UIWidgetsInputPlotEntityData.TraceColor, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUIElementColor: 'UIElementColor' from Contact.<br/>
		/// IVec3: 'Vec3' from Morrison.<br/>
		/// </remarks>
		public union TraceColorUnion(IUIElementColor, IVec3);

		/// <summary>
		/// The type of UIWidgetsInputPlotEntityData.BackgroundAppearance, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUIWidgetsAppearance?: 'UIWidgetsAppearance' from Contact.<br/>
		/// IRimeFillStyle?: 'RimeFillStyle' from Morrison.<br/>
		/// </remarks>
		public union BackgroundAppearanceUnion(IUIWidgetsAppearance?, IRimeFillStyle?);

		/// <remarks>
		/// TraceColor: 'UIElementColor' in Contact, 'Vec3' in Morrison.<br/>
		/// Flags: Blittable in Contact, Blittable | Homogeneous | LayoutImmutable in Morrison.<br/>
		/// Default: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 } in Contact, { x: 1.0, y: 1.0, z: 1.0 } in Morrison.<br/>
		/// </remarks>
		TraceColorUnion TraceColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideTraceColor: 'Vec4' in Contact, Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Contact, Morrison.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 } in Contact, Morrison.<br/>
		/// </remarks>
		IVec4 OverrideTraceColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// YAxisMin: 'Float32' in Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Morrison.<br/>
		/// Default: 0.0 in Contact, Morrison.<br/>
		/// </remarks>
		float YAxisMin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// YAxisMax: 'Float32' in Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Morrison.<br/>
		/// Default: 1.0 in Contact, Morrison.<br/>
		/// </remarks>
		float YAxisMax
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlotDuration: 'Float32' in Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Morrison.<br/>
		/// Default: 2.0 in Contact, Morrison.<br/>
		/// </remarks>
		float PlotDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawStyle: 'UIWidgetsInputPlotDrawStyle' in Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Morrison.<br/>
		/// Default: 0 in Contact, Morrison.<br/>
		/// </remarks>
		UIWidgetsInputPlotDrawStyle DrawStyle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HorizontalResolution: 'UInt32' in Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Morrison.<br/>
		/// Default: 100 in Contact, Morrison.<br/>
		/// </remarks>
		uint HorizontalResolution
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BackgroundAppearance: 'UIWidgetsAppearance' in Contact, 'RimeFillStyle' in Morrison.<br/>
		/// Flags: none in Contact, Morrison.<br/>
		/// </remarks>
		BackgroundAppearanceUnion BackgroundAppearance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TraceThickness: 'Float32' in Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Morrison.<br/>
		/// Default: 1.0 in Contact, Morrison.<br/>
		/// </remarks>
		float TraceThickness
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlotFadeRate: 'Float32' in Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Morrison.<br/>
		/// Default: 0.0 in Contact, Morrison.<br/>
		/// </remarks>
		float PlotFadeRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlotInput: 'Float32' in Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Morrison.<br/>
		/// Default: 0.0 in Contact, Morrison.<br/>
		/// </remarks>
		float PlotInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawFilled: 'Boolean' in Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Morrison.<br/>
		/// Default: false in Contact, Morrison.<br/>
		/// </remarks>
		bool DrawFilled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AntiAlias: 'Boolean' in Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Morrison.<br/>
		/// Default: false in Contact, Morrison.<br/>
		/// </remarks>
		bool AntiAlias
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TraceColorAlpha: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 1.0 in Morrison.<br/>
		/// </remarks>
		float TraceColorAlpha
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
