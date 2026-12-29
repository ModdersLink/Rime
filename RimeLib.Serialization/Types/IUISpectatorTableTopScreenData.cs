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
	/// UISpectatorTableTopScreenData, declared in Havana, PVZGW1, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana, PVZGW1, Warsaw.<br/>
	/// </remarks>
	public interface IUISpectatorTableTopScreenData :
		IBFUICppScreenData
	{
		/// <remarks>
		/// MapWidgetHelperData: 'UIMapWidgetHelperData' in Havana, PVZGW1, Warsaw.<br/>
		/// Flags: Blittable in Havana, PVZGW1, Warsaw.<br/>
		/// Default: { MapFocusMargins: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, VisualWidgetType: 0 } in Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		IUIMapWidgetHelperData MapWidgetHelperData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelectedObjectBackgroundColor: 'UIElementColor' in Havana, PVZGW1, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Warsaw.<br/>
		/// Default: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" } in Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		IUIElementColor SelectedObjectBackgroundColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelectedObjectFont: 'UIElementFontStyle' in Havana, PVZGW1, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		IUIElementFontStyle? SelectedObjectFont
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelectedObjectTextPadding: 'Vec2' in Havana, PVZGW1, Warsaw.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Havana, PVZGW1, Warsaw.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		IVec2 SelectedObjectTextPadding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelectedObjectTextOffset: 'Vec2' in Havana, PVZGW1, Warsaw.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Havana, PVZGW1, Warsaw.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		IVec2 SelectedObjectTextOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZoomTickEventStep: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0.1 in Havana.<br/>
		/// </remarks>
		float ZoomTickEventStep
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
