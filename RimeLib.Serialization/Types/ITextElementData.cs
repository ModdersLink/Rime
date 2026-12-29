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
	/// TextElementData, declared in Incom, PVZGW3, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, PVZGW3, Walrus.<br/>
	/// </remarks>
	public interface ITextElementData :
		IWSUIElementEntityData,
		IRimeElementBaseData
	{
		/// <summary>
		/// The type of TextElementData.FontStyle, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUIElementFontStyle?: 'UIElementFontStyle' from Incom, Walrus.<br/>
		/// IRimeFontStyle?: 'RimeFontStyle' from PVZGW3.<br/>
		/// </remarks>
		public union FontStyleUnion(IUIElementFontStyle?, IRimeFontStyle?);

		/// <summary>
		/// The type of TextElementData.FontEffect, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUIElementFontEffect?: 'UIElementFontEffect' from Incom, Walrus.<br/>
		/// IRimeFontEffect?: 'RimeFontEffect' from PVZGW3.<br/>
		/// </remarks>
		public union FontEffectUnion(IUIElementFontEffect?, IRimeFontEffect?);

		/// <remarks>
		/// BoldStyle: 'CustomTextElementStyleMapEntry' in Incom, Walrus.<br/>
		/// Flags: none in Incom, Walrus.<br/>
		/// Default: { FontStyle: null, FontEffect: null, FontPaletteIndex: 0 } in Incom, Walrus.<br/>
		/// </remarks>
		ICustomTextElementStyleMapEntry BoldStyle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeaderStyle: 'CustomTextElementStyleMapEntry' in Incom, Walrus.<br/>
		/// Flags: none in Incom, Walrus.<br/>
		/// Default: { FontStyle: null, FontEffect: null, FontPaletteIndex: 0 } in Incom, Walrus.<br/>
		/// </remarks>
		ICustomTextElementStyleMapEntry HeaderStyle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StrikeThroughStyle: 'CustomTextElementStyleMapEntry' in Incom, Walrus.<br/>
		/// Flags: none in Incom, Walrus.<br/>
		/// Default: { FontStyle: null, FontEffect: null, FontPaletteIndex: 0 } in Incom, Walrus.<br/>
		/// </remarks>
		ICustomTextElementStyleMapEntry StrikeThroughStyle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalizedString: 'LocalizedString' in Incom, PVZGW3, Walrus.<br/>
		/// Flags: none in Incom, PVZGW3, Walrus.<br/>
		/// </remarks>
		ILocalizedString? LocalizedString
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalizedStringId: 'LocalizedStringId' in Incom, PVZGW3, Walrus.<br/>
		/// Flags: none in Incom, PVZGW3, Walrus.<br/>
		/// </remarks>
		ILocalizedStringId? LocalizedStringId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FontStyle: 'UIElementFontStyle' in Incom, Walrus, 'RimeFontStyle' in PVZGW3.<br/>
		/// Flags: none in Incom, PVZGW3, Walrus.<br/>
		/// </remarks>
		FontStyleUnion FontStyle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FontEffect: 'UIElementFontEffect' in Incom, Walrus, 'RimeFontEffect' in PVZGW3.<br/>
		/// Flags: none in Incom, PVZGW3, Walrus.<br/>
		/// </remarks>
		FontEffectUnion FontEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Animation: 'UITextAnimation' in Incom, Walrus.<br/>
		/// Flags: none in Incom, Walrus.<br/>
		/// </remarks>
		IUITextAnimation? Animation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StaticStringIdHash: 'UInt32' in Incom, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, PVZGW3, Walrus.<br/>
		/// Default: 0 in Incom, PVZGW3, Walrus.<br/>
		/// </remarks>
		uint StaticStringIdHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Text: 'CString' in Incom, PVZGW3, Walrus.<br/>
		/// Flags: LayoutImmutable in Incom, PVZGW3, Walrus.<br/>
		/// Default: "" in Incom, PVZGW3, Walrus.<br/>
		/// </remarks>
		string Text
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimationProgress: 'Float32' in Incom, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, PVZGW3, Walrus.<br/>
		/// Default: 0.0 in Incom, PVZGW3, Walrus.<br/>
		/// </remarks>
		float AnimationProgress
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FontPaletteIndex: 'Int32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 0 in Incom, Walrus.<br/>
		/// </remarks>
		int FontPaletteIndex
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
		/// ForcedInputType: 'TextElementInputType' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0 in Incom.<br/>
		/// </remarks>
		TextElementInputType ForcedInputType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LimitTextLengthCharacterCount: 'UInt32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 1 in Incom.<br/>
		/// </remarks>
		uint LimitTextLengthCharacterCount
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
		/// MinimumFontSize: 'Float32' in Incom, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, PVZGW3, Walrus.<br/>
		/// Default: 16.0 in Incom, PVZGW3, Walrus.<br/>
		/// </remarks>
		float MinimumFontSize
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
		/// RefreshOnControlSchemeChange: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: true in Incom.<br/>
		/// </remarks>
		bool RefreshOnControlSchemeChange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceInputType: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: false in Incom.<br/>
		/// </remarks>
		bool ForceInputType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LimitTextLength: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: false in Incom.<br/>
		/// </remarks>
		bool LimitTextLength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseMarkdown: 'Boolean' in Incom, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, PVZGW3, Walrus.<br/>
		/// Default: false in Incom, Walrus, true in PVZGW3.<br/>
		/// </remarks>
		bool UseMarkdown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseFontColor: 'Boolean' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: false in Incom, Walrus.<br/>
		/// </remarks>
		bool UseFontColor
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
		/// StoreContent: 'Boolean' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: false in Incom, Walrus.<br/>
		/// </remarks>
		bool StoreContent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CustomStyle: 'CustomTextElementStyleMapEntry' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// Default: { FontStyle: null, FontEffect: null } in PVZGW3.<br/>
		/// </remarks>
		ICustomTextElementStyleMapEntry CustomStyle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StyleMap: 'TextElementStyleMapEntry[]' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IList<ITextElementStyleMapEntry> StyleMap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LoadingTips: 'UILevelTipData' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IUILevelTipData? LoadingTips
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LoadingTextType: 'LoadingTextType' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 0 in PVZGW3.<br/>
		/// </remarks>
		LoadingTextType LoadingTextType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextResolution: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 1.0 in PVZGW3.<br/>
		/// </remarks>
		float TextResolution
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimateInGlyphs: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: false in PVZGW3.<br/>
		/// </remarks>
		bool AnimateInGlyphs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseLocaleDirection: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: false in PVZGW3.<br/>
		/// </remarks>
		bool UseLocaleDirection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StripHTMLTags: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: false in PVZGW3.<br/>
		/// </remarks>
		bool StripHTMLTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableMarkdown: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: false in PVZGW3.<br/>
		/// </remarks>
		bool DisableMarkdown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlurLightnessSettings: 'UIBlurLightnessSettings' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IUIBlurLightnessSettings? BlurLightnessSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlurredTextBackground: 'UIBlurredTextBackgroundElementSettings' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IUIBlurredTextBackgroundElementSettings? BlurredTextBackground
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlurredFill: 'Boolean' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: false in Walrus.<br/>
		/// </remarks>
		bool BlurredFill
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
