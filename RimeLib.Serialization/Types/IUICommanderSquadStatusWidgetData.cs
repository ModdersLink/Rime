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
	/// UICommanderSquadStatusWidgetData, declared in Havana, PVZGW1, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana, PVZGW1, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface IUICommanderSquadStatusWidgetData :
		IBFUIWidgetEntityData
	{
		/// <summary>
		/// The type of UICommanderSquadStatusWidgetData.SquadInfoBackgroundData, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUIElementFillData?: 'UIElementFillData' from Havana, PVZGW1, Warsaw.<br/>
		/// IBFUILegacyElementFillData?: 'BFUILegacyElementFillData' from Tunguska.<br/>
		/// </remarks>
		public union SquadInfoBackgroundDataUnion(IUIElementFillData?, IBFUILegacyElementFillData?);

		/// <summary>
		/// The type of UICommanderSquadStatusWidgetData.SquadInfoMutinyBackgroundData, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUIElementFillData?: 'UIElementFillData' from Havana, PVZGW1, Warsaw.<br/>
		/// IBFUILegacyElementFillData?: 'BFUILegacyElementFillData' from Tunguska.<br/>
		/// </remarks>
		public union SquadInfoMutinyBackgroundDataUnion(IUIElementFillData?, IBFUILegacyElementFillData?);

		/// <summary>
		/// The type of UICommanderSquadStatusWidgetData.SquadIconBackgroundData, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUIElementFillData?: 'UIElementFillData' from Havana, PVZGW1, Warsaw.<br/>
		/// IBFUILegacyElementFillData?: 'BFUILegacyElementFillData' from Tunguska.<br/>
		/// </remarks>
		public union SquadIconBackgroundDataUnion(IUIElementFillData?, IBFUILegacyElementFillData?);

		/// <summary>
		/// The type of UICommanderSquadStatusWidgetData.SquadIconMutinyBackgroundData, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUIElementFillData?: 'UIElementFillData' from Havana, PVZGW1, Warsaw.<br/>
		/// IBFUILegacyElementFillData?: 'BFUILegacyElementFillData' from Tunguska.<br/>
		/// </remarks>
		public union SquadIconMutinyBackgroundDataUnion(IUIElementFillData?, IBFUILegacyElementFillData?);

		/// <summary>
		/// The type of UICommanderSquadStatusWidgetData.SquadBarOffset, which differs between games.
		/// </summary>
		/// <remarks>
		/// float: 'Float32' from Havana, Tunguska, Warsaw.<br/>
		/// IVec2: 'Vec2' from PVZGW1.<br/>
		/// </remarks>
		public union SquadBarOffsetUnion(float, IVec2);

		/// <remarks>
		/// UnavailabilityColor: 'UIElementColor' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Warsaw, Blittable in Tunguska.<br/>
		/// Default: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" } in Havana, PVZGW1, Warsaw, { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 } in Tunguska.<br/>
		/// </remarks>
		IUIElementColor UnavailabilityColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PromoteFeedback: 'PerkFeedback' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// Default: { IconRect: { x: 0.0, y: 5.0, z: 28.0, w: 28.0 }, IconRectMinimized: { x: 0.0, y: 0.0, z: 10.0, w: 10.0 }, IconTextureId: "", IconFillData: null, IconPulseRate: 0.0, IconTransitionTime: 0.0 } in Havana.<br/>
		/// </remarks>
		IPerkFeedback PromoteFeedback
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RerouteFeedback: 'PerkFeedback' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// Default: { IconRect: { x: 0.0, y: 5.0, z: 28.0, w: 28.0 }, IconRectMinimized: { x: 0.0, y: 0.0, z: 10.0, w: 10.0 }, IconTextureId: "", IconFillData: null, IconPulseRate: 0.0, IconTransitionTime: 0.0 } in Havana.<br/>
		/// </remarks>
		IPerkFeedback RerouteFeedback
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RowSpacing: 'Int32' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 2 in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		int RowSpacing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SquadLeaderSpace: 'Int32' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 30 in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		int SquadLeaderSpace
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SquadMemberSpace: 'Int32' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 30 in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		int SquadMemberSpace
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextPadding: 'Int32' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 4 in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		int TextPadding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SquadInfoBackgroundData: 'UIElementFillData' in Havana, PVZGW1, Warsaw, 'BFUILegacyElementFillData' in Tunguska.<br/>
		/// Flags: none in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		SquadInfoBackgroundDataUnion SquadInfoBackgroundData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SquadInfoMutinyBackgroundData: 'UIElementFillData' in Havana, PVZGW1, Warsaw, 'BFUILegacyElementFillData' in Tunguska.<br/>
		/// Flags: none in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		SquadInfoMutinyBackgroundDataUnion SquadInfoMutinyBackgroundData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SquadIconBackgroundData: 'UIElementFillData' in Havana, PVZGW1, Warsaw, 'BFUILegacyElementFillData' in Tunguska.<br/>
		/// Flags: none in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		SquadIconBackgroundDataUnion SquadIconBackgroundData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SquadIconMutinyBackgroundData: 'UIElementFillData' in Havana, PVZGW1, Warsaw, 'BFUILegacyElementFillData' in Tunguska.<br/>
		/// Flags: none in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		SquadIconMutinyBackgroundDataUnion SquadIconMutinyBackgroundData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SquadIconBackgroundSize: 'Vec2' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: { x: 28.0, y: 28.0 } in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IVec2 SquadIconBackgroundSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SquadInfoBackgroundSize: 'Vec2' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: { x: 100.0, y: 50.0 } in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IVec2 SquadInfoBackgroundSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScrollBarStyle: 'UIElementScrollbarStyle' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IUIElementScrollbarStyle? ScrollBarStyle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelectedCellFill: 'UIElementFillData' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IUIElementFillData? SelectedCellFill
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnselectedCellFill: 'UIElementFillData' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IUIElementFillData? UnselectedCellFill
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SquadBarStyleSelected: 'UIElementStatbarStyle' in Havana, Tunguska, Warsaw.<br/>
		/// Flags: none in Havana, Tunguska, Warsaw.<br/>
		/// </remarks>
		IUIElementStatbarStyle? SquadBarStyleSelected
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SquadBarStyleUnselected: 'UIElementStatbarStyle' in Havana, Tunguska, Warsaw.<br/>
		/// Flags: none in Havana, Tunguska, Warsaw.<br/>
		/// </remarks>
		IUIElementStatbarStyle? SquadBarStyleUnselected
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SquadBarHeight: 'Float32' in Havana, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Tunguska, Warsaw.<br/>
		/// Default: 2.0 in Havana, Tunguska, Warsaw.<br/>
		/// </remarks>
		float SquadBarHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SquadBarOffset: 'Float32' in Havana, Tunguska, Warsaw, 'Vec2' in PVZGW1.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Tunguska, Warsaw, Blittable | Homogeneous | LayoutImmutable in PVZGW1.<br/>
		/// Default: 3.0 in Havana, Tunguska, Warsaw, { x: 0.0, y: 0.0 } in PVZGW1.<br/>
		/// </remarks>
		SquadBarOffsetUnion SquadBarOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerFont: 'UIElementFontStyle' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IUIElementFontStyle? PlayerFont
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SquadLeaderVOIPIconXOffset: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 213.0 in Havana.<br/>
		/// </remarks>
		float SquadLeaderVOIPIconXOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SquadLeaderVOIPIconYOffset: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 23.0 in Havana.<br/>
		/// </remarks>
		float SquadLeaderVOIPIconYOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PromoteFeedbackDuration: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0.0 in Havana.<br/>
		/// </remarks>
		float PromoteFeedbackDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SquadBarStyle: 'BFUIElement3SliceStatbarAlignedStyle' in PVZGW1.<br/>
		/// Flags: none in PVZGW1.<br/>
		/// </remarks>
		IBFUIElement3SliceStatbarAlignedStyle? SquadBarStyle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SquadBarSize: 'Vec2' in PVZGW1.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in PVZGW1.<br/>
		/// Default: { x: 0.0, y: 0.0 } in PVZGW1.<br/>
		/// </remarks>
		IVec2 SquadBarSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerEffect: 'UIElementFontEffect' in Tunguska.<br/>
		/// Flags: none in Tunguska.<br/>
		/// </remarks>
		IUIElementFontEffect? PlayerEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
