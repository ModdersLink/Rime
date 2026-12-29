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
	/// UINPXTooltipWidgetData, declared in Havana, PVZGW1, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana, PVZGW1, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface IUINPXTooltipWidgetData :
		IBFUIWidgetEntityData
	{
		/// <summary>
		/// The type of UINPXTooltipWidgetData.InputEaterFill, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUIElementFillData?: 'UIElementFillData' from Havana, PVZGW1, Warsaw.<br/>
		/// IBFUILegacyElementFillData?: 'BFUILegacyElementFillData' from Tunguska.<br/>
		/// </remarks>
		public union InputEaterFillUnion(IUIElementFillData?, IBFUILegacyElementFillData?);

		/// <remarks>
		/// ParentScreenRect: 'Vec4' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 1280.0, w: 720.0 } in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IVec4 ParentScreenRect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TitleLowerPadding: 'Float32' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 10.0 in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		float TitleLowerPadding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ContentAlpha: 'Float32' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 1.0 in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		float ContentAlpha
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CloseAction: 'UIInputAction' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 7 in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		UIInputAction CloseAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IconTextureIds: 'CString[]' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IList<string> IconTextureIds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreBlinkTime: 'Float32' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 1.0 in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		float PreBlinkTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CursorBlinkRate: 'Float32' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 30.0 in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		float CursorBlinkRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExpansionTime: 'Float32' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 1.0 in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		float ExpansionTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TitleTextRate: 'Float32' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 150.0 in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		float TitleTextRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TitleTypingAnimationTime: 'Float32' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 0.25 in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		float TitleTypingAnimationTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SecondaryBlinkTime: 'Float32' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 1.0 in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		float SecondaryBlinkTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WaitingTime: 'Float32' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 1.0 in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		float WaitingTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TitleBodyFadeTime: 'Float32' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 1.0 in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		float TitleBodyFadeTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShrinkTime: 'Float32' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 1.0 in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		float ShrinkTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PostBlinkTime: 'Float32' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 1.0 in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		float PostBlinkTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FullscreenBackgroundFadeInDuration: 'Float32' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 0.25 in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		float FullscreenBackgroundFadeInDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FullscreenBackgroundFadeOutDuration: 'Float32' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 0.25 in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		float FullscreenBackgroundFadeOutDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IconTextOffset: 'Float32' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 10.0 in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		float IconTextOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PresetLayouts: 'UINPXTooltipWidgetLayout[]' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IList<IUINPXTooltipWidgetLayout> PresetLayouts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PaddingAfterButton: 'Float32' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 10.0 in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		float PaddingAfterButton
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputEaterFill: 'UIElementFillData' in Havana, PVZGW1, Warsaw, 'BFUILegacyElementFillData' in Tunguska.<br/>
		/// Flags: none in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		InputEaterFillUnion InputEaterFill
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShowAnimationDrop: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: true in Havana.<br/>
		/// </remarks>
		bool ShowAnimationDrop
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockedByScreen: 'Boolean' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: false in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool BlockedByScreen
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
