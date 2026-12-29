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
	/// UIAvailableSquadsWidgetData, declared in Havana, PVZGW1, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana, PVZGW1, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface IUIAvailableSquadsWidgetData :
		IBFUIWidgetEntityData
	{
		/// <summary>
		/// The type of UIAvailableSquadsWidgetData.TableStyle, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUIElementTableStyle?: 'UIElementTableStyle' from Havana, PVZGW1, Warsaw.<br/>
		/// IBFUILegacyElementTableStyle?: 'BFUILegacyElementTableStyle' from Tunguska.<br/>
		/// </remarks>
		public union TableStyleUnion(IUIElementTableStyle?, IBFUILegacyElementTableStyle?);

		/// <summary>
		/// The type of UIAvailableSquadsWidgetData.SelectedRowFill, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUIElementFillData?: 'UIElementFillData' from Havana, PVZGW1, Warsaw.<br/>
		/// IBFUILegacyElementFillData?: 'BFUILegacyElementFillData' from Tunguska.<br/>
		/// </remarks>
		public union SelectedRowFillUnion(IUIElementFillData?, IBFUILegacyElementFillData?);

		/// <summary>
		/// The type of UIAvailableSquadsWidgetData.SelectedRowFillNoFocus, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUIElementFillData?: 'UIElementFillData' from Havana, PVZGW1, Warsaw.<br/>
		/// IBFUILegacyElementFillData?: 'BFUILegacyElementFillData' from Tunguska.<br/>
		/// </remarks>
		public union SelectedRowFillNoFocusUnion(IUIElementFillData?, IBFUILegacyElementFillData?);

		/// <summary>
		/// The type of UIAvailableSquadsWidgetData.ListBackgroundFill, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUIElementFillData?: 'UIElementFillData' from Havana, PVZGW1, Warsaw.<br/>
		/// IBFUILegacyElementFillData?: 'BFUILegacyElementFillData' from Tunguska.<br/>
		/// </remarks>
		public union ListBackgroundFillUnion(IUIElementFillData?, IBFUILegacyElementFillData?);

		/// <remarks>
		/// SelectedSquadDisabledColor: 'UIElementColor' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Warsaw, Blittable in Tunguska.<br/>
		/// Default: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" } in Havana, PVZGW1, Warsaw, { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 } in Tunguska.<br/>
		/// </remarks>
		IUIElementColor SelectedSquadDisabledColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RowHeight: 'UInt32' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 24 in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		uint RowHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Font: 'UIElementFontStyle' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IUIElementFontStyle? Font
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FontLocalSquad: 'UIElementFontStyle' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IUIElementFontStyle? FontLocalSquad
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelectedRowFontLocalSquad: 'UIElementFontStyle' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IUIElementFontStyle? SelectedRowFontLocalSquad
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelectedRowFontNoFocusLocalSquad: 'UIElementFontStyle' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IUIElementFontStyle? SelectedRowFontNoFocusLocalSquad
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TableStyle: 'UIElementTableStyle' in Havana, PVZGW1, Warsaw, 'BFUILegacyElementTableStyle' in Tunguska.<br/>
		/// Flags: none in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		TableStyleUnion TableStyle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CellSpacing: 'UInt32' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 1 in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		uint CellSpacing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KillsCellWidth: 'UInt32' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 32 in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		uint KillsCellWidth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeathsCellWidth: 'UInt32' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 32 in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		uint DeathsCellWidth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScoreCellWidth: 'UInt32' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 64 in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		uint ScoreCellWidth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelectedRowFill: 'UIElementFillData' in Havana, PVZGW1, Warsaw, 'BFUILegacyElementFillData' in Tunguska.<br/>
		/// Flags: none in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		SelectedRowFillUnion SelectedRowFill
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelectedRowFont: 'UIElementFontStyle' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IUIElementFontStyle? SelectedRowFont
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelectedRowFillNoFocus: 'UIElementFillData' in Havana, PVZGW1, Warsaw, 'BFUILegacyElementFillData' in Tunguska.<br/>
		/// Flags: none in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		SelectedRowFillNoFocusUnion SelectedRowFillNoFocus
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelectedRowFontNoFocus: 'UIElementFontStyle' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IUIElementFontStyle? SelectedRowFontNoFocus
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScrollbarWidth: 'UInt32' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 0 in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		uint ScrollbarWidth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScrollbarMargin: 'UInt32' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 5 in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		uint ScrollbarMargin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ListBackgroundFill: 'UIElementFillData' in Havana, PVZGW1, Warsaw, 'BFUILegacyElementFillData' in Tunguska.<br/>
		/// Flags: none in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		ListBackgroundFillUnion ListBackgroundFill
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SquadPlayersIconWidth: 'Float32' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 26.0 in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		float SquadPlayersIconWidth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FontEffect: 'UIElementFontEffect' in Tunguska.<br/>
		/// Flags: none in Tunguska.<br/>
		/// </remarks>
		IUIElementFontEffect? FontEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EffectLocalSquad: 'UIElementFontEffect' in Tunguska.<br/>
		/// Flags: none in Tunguska.<br/>
		/// </remarks>
		IUIElementFontEffect? EffectLocalSquad
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelectedRowEffectLocalSquad: 'UIElementFontEffect' in Tunguska.<br/>
		/// Flags: none in Tunguska.<br/>
		/// </remarks>
		IUIElementFontEffect? SelectedRowEffectLocalSquad
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelectedRowEffectNoFocusLocalSquad: 'UIElementFontEffect' in Tunguska.<br/>
		/// Flags: none in Tunguska.<br/>
		/// </remarks>
		IUIElementFontEffect? SelectedRowEffectNoFocusLocalSquad
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelectedRowEffect: 'UIElementFontEffect' in Tunguska.<br/>
		/// Flags: none in Tunguska.<br/>
		/// </remarks>
		IUIElementFontEffect? SelectedRowEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelectedRowEffectNoFocus: 'UIElementFontEffect' in Tunguska.<br/>
		/// Flags: none in Tunguska.<br/>
		/// </remarks>
		IUIElementFontEffect? SelectedRowEffectNoFocus
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
