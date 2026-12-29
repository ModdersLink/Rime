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
	/// BFUIElementTextFieldEntityData, declared in Casablanca, Kingston, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Kingston, Tunguska.<br/>
	/// </remarks>
	public interface IBFUIElementTextFieldEntityData :
		IBFUIElementEntityData,
		IBFUILegacyElementEntityData
	{
		/// <summary>
		/// The type of BFUIElementTextFieldEntityData.FontStyle, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUIElementFontStyle?: 'UIElementFontStyle' from Casablanca, Tunguska.<br/>
		/// IRimeFontStyle?: 'RimeFontStyle' from Kingston.<br/>
		/// </remarks>
		public union FontStyleUnion(IUIElementFontStyle?, IRimeFontStyle?);

		/// <summary>
		/// The type of BFUIElementTextFieldEntityData.FontEffect, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUIElementFontEffect?: 'UIElementFontEffect' from Casablanca, Tunguska.<br/>
		/// IRimeFontEffect?: 'RimeFontEffect' from Kingston.<br/>
		/// </remarks>
		public union FontEffectUnion(IUIElementFontEffect?, IRimeFontEffect?);

		/// <remarks>
		/// Text: 'BFUILegacyElementText' in Casablanca, Tunguska.<br/>
		/// Flags: none in Casablanca, Tunguska.<br/>
		/// Default: { Sid: "", VerticalAlignment: 2, HorizonalAlignment: 2, HorizonalAlignmentForRTL: 1, Wordwrap: false } in Casablanca, Tunguska.<br/>
		/// </remarks>
		IBFUILegacyElementText Text
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FontStyle: 'UIElementFontStyle' in Casablanca, Tunguska, 'RimeFontStyle' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		FontStyleUnion FontStyle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FontEffect: 'UIElementFontEffect' in Casablanca, Tunguska, 'RimeFontEffect' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		FontEffectUnion FontEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextOffset: 'Float32' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: 0.0 in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		float TextOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoAdjustMaxWidth: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 0.0 in Casablanca, Kingston.<br/>
		/// </remarks>
		float AutoAdjustMaxWidth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoAdjustLeftPadding: 'Float32' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: 5.0 in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		float AutoAdjustLeftPadding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoAdjustRightPadding: 'Float32' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: 5.0 in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		float AutoAdjustRightPadding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoScroll: 'UIAutoScroll' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: 0 in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		UIAutoScroll AutoScroll
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldText: 'CString' in Casablanca, Tunguska.<br/>
		/// Flags: LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: "" in Casablanca, Tunguska.<br/>
		/// </remarks>
		string FieldText
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalizedText: 'LocalizedString' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		ILocalizedString? LocalizedText
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RowSpacing: 'Float32' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: 0.0 in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		float RowSpacing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlendMode: 'UIBlendMode' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: 1 in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		new UIBlendMode BlendMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZOrder: 'Int32' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: 0 in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		int ZOrder
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoAdjustWidth: 'Boolean' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: false in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		bool AutoAdjustWidth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClipToRect: 'Boolean' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: false in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		bool ClipToRect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Password: 'Boolean' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: false in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		bool Password
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WordWrap: 'Boolean' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: false in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		bool WordWrap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PixelSnapping: 'Boolean' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: true in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		bool PixelSnapping
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseColorAsOverlay: 'Boolean' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: false in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		bool UseColorAsOverlay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideBlendMode: 'Boolean' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: false in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		bool OverrideBlendMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableAutoLocalization: 'Boolean' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: false in Casablanca, Kingston.<br/>
		/// </remarks>
		bool DisableAutoLocalization
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugString: 'CString' in Kingston.<br/>
		/// Flags: LayoutImmutable in Kingston.<br/>
		/// Default: "" in Kingston.<br/>
		/// </remarks>
		string DebugString
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Sid: 'CString' in Kingston.<br/>
		/// Flags: LayoutImmutable in Kingston.<br/>
		/// Default: "" in Kingston.<br/>
		/// </remarks>
		string Sid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HorizontalAlignment: 'UIElementAlignment' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 2 in Kingston.<br/>
		/// </remarks>
		UIElementAlignment HorizontalAlignment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HorizontalAlignmentForRTL: 'UIElementAlignment' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 1 in Kingston.<br/>
		/// </remarks>
		UIElementAlignment HorizontalAlignmentForRTL
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VerticalAlignment: 'UIElementAlignment' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 2 in Kingston.<br/>
		/// </remarks>
		UIElementAlignment VerticalAlignment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
