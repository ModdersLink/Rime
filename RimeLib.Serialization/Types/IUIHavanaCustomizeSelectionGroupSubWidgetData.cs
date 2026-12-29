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
	/// UIHavanaCustomizeSelectionGroupSubWidgetData, declared in Havana.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana.<br/>
	/// </remarks>
	public interface IUIHavanaCustomizeSelectionGroupSubWidgetData :
		IBFUIWidgetEntityData
	{
		/// <remarks>
		/// NewContentIconTint: 'IconColorTint' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// Default: { Normal: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" }, Hovered: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" }, Selected: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" } } in Havana.<br/>
		/// </remarks>
		IIconColorTint NewContentIconTint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelectInputActions: 'InputActionInfo[]' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IList<IInputActionInfo> SelectInputActions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IconDisabledAlpha: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0.06 in Havana.<br/>
		/// </remarks>
		float IconDisabledAlpha
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BackgroundStyle: 'UIElementButtonStyle' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IUIElementButtonStyle? BackgroundStyle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LabelStyle: 'UIElementButtonStyle' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IUIElementButtonStyle? LabelStyle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelectString: 'CString' in Havana.<br/>
		/// Flags: LayoutImmutable in Havana.<br/>
		/// Default: "ID_M_SELECT" in Havana.<br/>
		/// </remarks>
		string SelectString
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
