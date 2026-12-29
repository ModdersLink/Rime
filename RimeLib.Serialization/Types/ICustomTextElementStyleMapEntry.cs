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
	/// CustomTextElementStyleMapEntry, declared in Incom, PVZGW3, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Incom, PVZGW3, Walrus.<br/>
	/// </remarks>
	public interface ICustomTextElementStyleMapEntry
	{
		/// <summary>
		/// The type of CustomTextElementStyleMapEntry.FontStyle, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUIElementFontStyle?: 'UIElementFontStyle' from Incom, Walrus.<br/>
		/// IRimeFontStyle?: 'RimeFontStyle' from PVZGW3.<br/>
		/// </remarks>
		public union FontStyleUnion(IUIElementFontStyle?, IRimeFontStyle?);

		/// <summary>
		/// The type of CustomTextElementStyleMapEntry.FontEffect, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUIElementFontEffect?: 'UIElementFontEffect' from Incom, Walrus.<br/>
		/// IRimeFontEffect?: 'RimeFontEffect' from PVZGW3.<br/>
		/// </remarks>
		public union FontEffectUnion(IUIElementFontEffect?, IRimeFontEffect?);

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
		/// FontPaletteIndex: 'Int32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 0 in Incom, Walrus.<br/>
		/// </remarks>
		int FontPaletteIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
