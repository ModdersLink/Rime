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
	/// UIWorldIconConfiguration, declared in Casablanca, Glacier, Havana, Kingston, PVZGW1, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Glacier, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface IUIWorldIconConfiguration
	{
		/// <summary>
		/// The type of UIWorldIconConfiguration.MapFont, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUIElementFontStyle?: 'UIElementFontStyle' from Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// IRimeFontStyle?: 'RimeFontStyle' from Kingston.<br/>
		/// </remarks>
		public union MapFontUnion(IUIElementFontStyle?, IRimeFontStyle?);

		/// <summary>
		/// The type of UIWorldIconConfiguration.MapEffect, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUIElementFontEffect?: 'UIElementFontEffect' from Casablanca, Tunguska.<br/>
		/// IRimeFontEffect?: 'RimeFontEffect' from Kingston.<br/>
		/// </remarks>
		public union MapEffectUnion(IUIElementFontEffect?, IRimeFontEffect?);

		/// <summary>
		/// The type of UIWorldIconConfiguration.HudFont, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUIElementFontStyle?: 'UIElementFontStyle' from Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// IRimeFontStyle?: 'RimeFontStyle' from Kingston.<br/>
		/// </remarks>
		public union HudFontUnion(IUIElementFontStyle?, IRimeFontStyle?);

		/// <summary>
		/// The type of UIWorldIconConfiguration.HudEffect, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUIElementFontEffect?: 'UIElementFontEffect' from Casablanca, Tunguska.<br/>
		/// IRimeFontEffect?: 'RimeFontEffect' from Kingston.<br/>
		/// </remarks>
		public union HudEffectUnion(IUIElementFontEffect?, IRimeFontEffect?);

		/// <remarks>
		/// LockingCfg: 'UILockingConfiguration' in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: { TextColor: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 }, Font: null, Effect: null, TextScale: 1.0, TextOffset: 0.0, DistanceScale: 60.0, DistanceMaxScaleMod: 0.8, DefaultTargetIcon: "locking.brackets", DefaultChevronIcon: "locking.square", LockingQuadSpacingStart: 0, LockedQuadSpacing: 0, LockTextOffset: 64, LockedText: "SHOOT", LockedGuidingText: "HOLD", NotLockedGuidingText: "LOST", DistanceTextOffset: 64, LockingBlinkRate: 0.175, PulseTargetChevronSpacing: 10, PulseDuration: 1.0, UnavalibleAlpha: 0.0 } in Casablanca, Tunguska, { TextColor: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" }, Font: null, TextScale: 1.0, TextOffset: 0.0, DistanceScale: 60.0, DistanceMaxScaleMod: 0.8, DefaultTargetIcon: "locking.brackets", DefaultChevronIcon: "locking.square", LockingQuadSpacingStart: 0, LockedQuadSpacing: 0, LockTextOffset: 64, LockedText: "SHOOT", LockedGuidingText: "HOLD", NotLockedGuidingText: "LOST", DistanceTextOffset: 64, LockingBlinkRate: 0.175, PulseTargetChevronSpacing: 10, PulseDuration: 1.0, UnavalibleAlpha: 0.0 } in Havana, PVZGW1, Warsaw, { TextColor: { Rgb: { X: 1.0, Y: 1.0, Z: 1.0 }, Alpha: 1.0 }, Effect: null, LockedText: "SHOOT", Font: null, LockedGuidingText: "HOLD", DefaultChevronIcon: "locking.square", NotLockedGuidingText: "LOST", DefaultTargetIcon: "locking.brackets", PulseDuration: 1.0, LockingBlinkRate: 0.175, TextScale: 1.0, PulseTargetChevronSpacing: 10, UnavalibleAlpha: 0.0, LockedQuadSpacing: 0, DistanceScale: 60.0, LockingQuadSpacingStart: 0, TextOffset: 0.0, DistanceMaxScaleMod: 0.8, DistanceTextOffset: 64, LockTextOffset: 64 } in Kingston.<br/>
		/// </remarks>
		IUILockingConfiguration LockingCfg
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StdColors: 'UIColorConfiguration' in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, none in Havana, PVZGW1, Warsaw, Blittable in Kingston, Tunguska.<br/>
		/// Default: { Neutral: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 }, Team: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 }, Squad: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 }, Enemy: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 }, Self: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 }, Team1: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 }, Team2: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 }, Team3: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 }, Team4: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 }, Commander: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 }, Spectator: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 }, Accent: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 }, SquadMemberName: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 }, TeamMemberName: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 }, EnemyPlayerName: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 }, Commorose: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 }, Admin: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 }, Rarity1: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 }, Rarity2: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 }, Rarity3: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 }, Rarity4: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 }, Rarity5: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 }, Foreground: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 }, Caution: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 }, DebugColor: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 }, SquadMember1: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 }, SquadMember2: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 }, SquadMember3: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 }, SquadMember4: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 }, SquadMember5: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 } } in Casablanca, { Neutral: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" }, Team: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" }, Squad: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" }, Enemy: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" }, Team1: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" }, Team2: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" }, Team3: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" }, Team4: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" }, Commander: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" }, Spectator: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" }, ObjectOfInterest1: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" }, ObjectOfInterest2: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" }, TaggedFriendlyNpc: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" }, StatBase: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" }, StatIncrease: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" }, StatDecrease: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" }, EnemySearch: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" }, EnemyInvestigate: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" }, SPScoringAmountColor: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" } } in Havana, { Neutral: { Rgb: { X: 1.0, Y: 1.0, Z: 1.0 }, Alpha: 1.0 }, SquadMember2: { Rgb: { X: 1.0, Y: 1.0, Z: 1.0 }, Alpha: 1.0 }, DebugColor: { Rgb: { X: 1.0, Y: 1.0, Z: 1.0 }, Alpha: 1.0 }, Enemy: { Rgb: { X: 1.0, Y: 1.0, Z: 1.0 }, Alpha: 1.0 }, Rarity2: { Rgb: { X: 1.0, Y: 1.0, Z: 1.0 }, Alpha: 1.0 }, Rarity5: { Rgb: { X: 1.0, Y: 1.0, Z: 1.0 }, Alpha: 1.0 }, Team1: { Rgb: { X: 1.0, Y: 1.0, Z: 1.0 }, Alpha: 1.0 }, SquadMemberName: { Rgb: { X: 1.0, Y: 1.0, Z: 1.0 }, Alpha: 1.0 }, Squad: { Rgb: { X: 1.0, Y: 1.0, Z: 1.0 }, Alpha: 1.0 }, Team4: { Rgb: { X: 1.0, Y: 1.0, Z: 1.0 }, Alpha: 1.0 }, TeamMemberName: { Rgb: { X: 1.0, Y: 1.0, Z: 1.0 }, Alpha: 1.0 }, Admin: { Rgb: { X: 1.0, Y: 1.0, Z: 1.0 }, Alpha: 1.0 }, Self: { Rgb: { X: 1.0, Y: 1.0, Z: 1.0 }, Alpha: 1.0 }, Foreground: { Rgb: { X: 1.0, Y: 1.0, Z: 1.0 }, Alpha: 1.0 }, EnemyPlayerName: { Rgb: { X: 1.0, Y: 1.0, Z: 1.0 }, Alpha: 1.0 }, Rarity4: { Rgb: { X: 1.0, Y: 1.0, Z: 1.0 }, Alpha: 1.0 }, Team: { Rgb: { X: 1.0, Y: 1.0, Z: 1.0 }, Alpha: 1.0 }, Rarity3: { Rgb: { X: 1.0, Y: 1.0, Z: 1.0 }, Alpha: 1.0 }, Team3: { Rgb: { X: 1.0, Y: 1.0, Z: 1.0 }, Alpha: 1.0 }, Accent: { Rgb: { X: 1.0, Y: 1.0, Z: 1.0 }, Alpha: 1.0 }, Commander: { Rgb: { X: 1.0, Y: 1.0, Z: 1.0 }, Alpha: 1.0 }, SquadMember5: { Rgb: { X: 1.0, Y: 1.0, Z: 1.0 }, Alpha: 1.0 }, CommoRose: { Rgb: { X: 1.0, Y: 1.0, Z: 1.0 }, Alpha: 1.0 }, SquadMember3: { Rgb: { X: 1.0, Y: 1.0, Z: 1.0 }, Alpha: 1.0 }, SquadMember4: { Rgb: { X: 1.0, Y: 1.0, Z: 1.0 }, Alpha: 1.0 }, SquadMember1: { Rgb: { X: 1.0, Y: 1.0, Z: 1.0 }, Alpha: 1.0 }, Caution: { Rgb: { X: 1.0, Y: 1.0, Z: 1.0 }, Alpha: 1.0 }, Team2: { Rgb: { X: 1.0, Y: 1.0, Z: 1.0 }, Alpha: 1.0 }, Spectator: { Rgb: { X: 1.0, Y: 1.0, Z: 1.0 }, Alpha: 1.0 }, Rarity1: { Rgb: { X: 1.0, Y: 1.0, Z: 1.0 }, Alpha: 1.0 } } in Kingston, { Neutral: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" }, Team: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" }, Squad: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" }, Enemy: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" }, Team1: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" }, Team2: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" }, Team3: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" }, Team4: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" } } in PVZGW1, { Neutral: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 }, Team: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 }, Squad: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 }, Enemy: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 }, Team1: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 }, Team2: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 }, Team3: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 }, Team4: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 }, Commander: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 }, Spectator: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 }, Accent: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 }, Investigate: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 } } in Tunguska, { Neutral: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" }, Team: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" }, Squad: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" }, Enemy: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" }, Team1: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" }, Team2: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" }, Team3: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" }, Team4: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" }, Commander: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" }, Spectator: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" } } in Warsaw.<br/>
		/// </remarks>
		IUIColorConfiguration StdColors
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractionDistanceIcon: 'UIInteractionDistanceIcon' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// Default: { InteractionIconOffset: { x: 0.0, y: 0.0, z: 0.0 }, IconBehavior: null, ProgressbarScale: 1.0, ProgressbarWidth: 2.0 } in Casablanca, { InteractionIconOffset: { X: 0.0, Y: 0.0, Z: 0.0 }, IconBehavior: null, ProgressbarScale: 1.0, ProgressbarWidth: 2.0 } in Kingston.<br/>
		/// </remarks>
		IUIInteractionDistanceIcon InteractionDistanceIcon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DakarInteractionDistanceIcon: 'UIInteractionDistanceIcon' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// Default: { InteractionIconOffset: { x: 0.0, y: 0.0, z: 0.0 }, IconBehavior: null, ProgressbarScale: 1.0, ProgressbarWidth: 2.0 } in Casablanca, { InteractionIconOffset: { X: 0.0, Y: 0.0, Z: 0.0 }, IconBehavior: null, ProgressbarScale: 1.0, ProgressbarWidth: 2.0 } in Kingston.<br/>
		/// </remarks>
		IUIInteractionDistanceIcon DakarInteractionDistanceIcon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClipCornerRadius: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 150.0 in Casablanca, Kingston.<br/>
		/// </remarks>
		float ClipCornerRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClipMarginsCfg: 'UIWorldIconClipMargins' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Kingston, Tunguska.<br/>
		/// Default: { Left: 0.0, Top: 0.0, Right: 0.0, Bottom: 0.0 } in Casablanca, Tunguska, { Bottom: 0.0, Left: 0.0, Top: 0.0, Right: 0.0 } in Kingston.<br/>
		/// </remarks>
		IUIWorldIconClipMargins ClipMarginsCfg
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Deploy3DClipMarginsCfg: 'UIWorldIconClipMargins' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Kingston, Tunguska.<br/>
		/// Default: { Left: 0.0, Top: 0.0, Right: 0.0, Bottom: 0.0 } in Casablanca, Tunguska, { Bottom: 0.0, Left: 0.0, Top: 0.0, Right: 0.0 } in Kingston.<br/>
		/// </remarks>
		IUIWorldIconClipMargins Deploy3DClipMarginsCfg
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpectatorOverviewClipMarginsCfg: 'UIWorldIconClipMargins' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Kingston, Tunguska.<br/>
		/// Default: { Left: 0.0, Top: 0.0, Right: 0.0, Bottom: 0.0 } in Casablanca, Tunguska, { Bottom: 0.0, Left: 0.0, Top: 0.0, Right: 0.0 } in Kingston.<br/>
		/// </remarks>
		IUIWorldIconClipMargins SpectatorOverviewClipMarginsCfg
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpectatorOverviewNoBordersClipMarginsCfg: 'UIWorldIconClipMargins' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Kingston, Tunguska.<br/>
		/// Default: { Left: 0.0, Top: 0.0, Right: 0.0, Bottom: 0.0 } in Casablanca, Tunguska, { Bottom: 0.0, Left: 0.0, Top: 0.0, Right: 0.0 } in Kingston.<br/>
		/// </remarks>
		IUIWorldIconClipMargins SpectatorOverviewNoBordersClipMarginsCfg
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultNametagCfg: 'UINametagConfiguration' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		IUINametagConfiguration? DefaultNametagCfg
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HardcoreNametagCfg: 'UINametagConfiguration' in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IUINametagConfiguration? HardcoreNametagCfg
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CoopNametagCfg: 'UINametagConfiguration' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		IUINametagConfiguration? CoopNametagCfg
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DakarNametagCfg: 'UINametagConfiguration' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		IUINametagConfiguration? DakarNametagCfg
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShieldIconCfg: 'UIShieldIconConfiguration' in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: { BlinkRate: 0.175, PortableGadgetIcon: "grenade", PortableShieldIcon: "grenade.dir", VehicleShieldIcon: "base" } in Casablanca, Havana, PVZGW1, Tunguska, Warsaw, { VehicleShieldIcon: "base", PortableGadgetIcon: "grenade", PortableShieldIcon: "grenade.dir", BlinkRate: 0.175 } in Kingston.<br/>
		/// </remarks>
		IUIShieldIconConfiguration ShieldIconCfg
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ColorBlindModes: 'UIColorConfiguration[]' in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IList<IUIColorConfiguration> ColorBlindModes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZoneDistanceCfg: 'UIWorldZoneDistanceConfiguration' in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: { CriticalDistance: 0.0, CloseDistance: 0.0 } in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IUIWorldZoneDistanceConfiguration ZoneDistanceCfg
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleRepairDamage: 'UIVehicleInteract' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// Default: { InteractAsset: null, IconName: "", IconBehavior: null, MaxNumIcons: 0, LowOnAmmoThreshold: 0.0 } in Casablanca, { InteractAsset: null, IconName: "", IconBehavior: null, LowOnAmmoThreshold: 0.0, MaxNumIcons: 0 } in Kingston.<br/>
		/// </remarks>
		IUIVehicleInteract VehicleRepairDamage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleResupplyAmmo: 'UIVehicleInteract' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// Default: { InteractAsset: null, IconName: "", IconBehavior: null, MaxNumIcons: 0, LowOnAmmoThreshold: 0.0 } in Casablanca, { InteractAsset: null, IconName: "", IconBehavior: null, LowOnAmmoThreshold: 0.0, MaxNumIcons: 0 } in Kingston.<br/>
		/// </remarks>
		IUIVehicleInteract VehicleResupplyAmmo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SoldierResupply: 'UISoldierInteract' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Kingston.<br/>
		/// Default: { MaxNumIcons: 0, MaxNumAmmoIcons: 0, MaxNumHealthIcons: 0, LowOnAmmoThreshold: 0.0, LowOnHealthThreshold: 0.0, LowOnHealthVehicleThreshold: 0.65, CooldownIconAlpha: 0.5 } in Casablanca, { CooldownIconAlpha: 0.5, MaxNumIcons: 0, LowOnHealthVehicleThreshold: 0.65, LowOnAmmoThreshold: 0.0, MaxNumAmmoIcons: 0, MaxNumHealthIcons: 0, LowOnHealthThreshold: 0.0 } in Kingston.<br/>
		/// </remarks>
		IUISoldierInteract SoldierResupply
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Fortification: 'UIFortification' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// Default: { IconName: "", BuiltIconName: "", IconBehavior: null, BuiltIconBehavior: null, SphereQueryRadius: 50.0, BackgroundOpacity: 0.15, BackgroundScale: 1.0 } in Casablanca, { IconName: "", BuiltIconBehavior: null, BuiltIconName: "", IconBehavior: null, BackgroundScale: 1.0, BackgroundOpacity: 0.15, SphereQueryRadius: 50.0 } in Kingston.<br/>
		/// </remarks>
		IUIFortification Fortification
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FortificationDensity: 'UIFortificationDensity' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// Default: { LowIconName: "", MediumIconName: "", HighIconName: "", LowThreshold: 4, HighThreshold: 11, IconBehavior: null, SphereQueryRadius: 50.0 } in Casablanca, { LowIconName: "", IconBehavior: null, MediumIconName: "", HighIconName: "", SphereQueryRadius: 50.0, LowThreshold: 4, HighThreshold: 11 } in Kingston.<br/>
		/// </remarks>
		IUIFortificationDensity FortificationDensity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RequestIconBlinkRate: 'Float32' in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 0.25 in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		float RequestIconBlinkRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KitIconVisibilityTime: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 7.0 in Casablanca, Kingston.<br/>
		/// </remarks>
		float KitIconVisibilityTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OcclusionNametagAlpha: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 0.25 in Casablanca, Kingston.<br/>
		/// </remarks>
		float OcclusionNametagAlpha
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OcclusionResupplyAlpha: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 0.25 in Casablanca, Kingston.<br/>
		/// </remarks>
		float OcclusionResupplyAlpha
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OcclusionVehicleAlpha: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 0.25 in Casablanca, Kingston.<br/>
		/// </remarks>
		float OcclusionVehicleAlpha
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OcclusionCapturePointAlpha: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 0.25 in Casablanca, Kingston.<br/>
		/// </remarks>
		float OcclusionCapturePointAlpha
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OcclusionFortificationAlpha: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 0.25 in Casablanca, Kingston.<br/>
		/// </remarks>
		float OcclusionFortificationAlpha
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OcclusionHQAlpha: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 0.25 in Casablanca, Kingston.<br/>
		/// </remarks>
		float OcclusionHQAlpha
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OcclusionProjectileAlpha: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 0.25 in Casablanca, Kingston.<br/>
		/// </remarks>
		float OcclusionProjectileAlpha
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OcclusionBombAlpha: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 0.25 in Casablanca, Kingston.<br/>
		/// </remarks>
		float OcclusionBombAlpha
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OcclusionAlphaFadeSpeeed: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 1.0 in Casablanca, Kingston.<br/>
		/// </remarks>
		float OcclusionAlphaFadeSpeeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GrenadeCfg: 'UIGrenadeConfiguration' in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: { IconVerticalOffset: 0.3, FadeStartDist: 15.0, DisappearDist: 20.0, WarningFadeStartDist: 5.0, WarningDisappearDist: 8.0, MaxScaleAtDist: 0.0, MinScaleAtDist: 12.0, MaxScale: 1.2, MinScale: 0.4, MagneticEdgeOffsetMultiplierNear: 3.0, MagneticEdgeOffsetMultiplierFar: 0.0, MagneticEdgeNearDist: 12.0, MagneticEdgeFarDist: 16.0 } in Casablanca, Havana, PVZGW1, Tunguska, Warsaw, { MagneticEdgeOffsetMultiplierFar: 0.0, IconVerticalOffset: 0.3, MaxScaleAtDist: 0.0, MinScaleAtDist: 12.0, MagneticEdgeNearDist: 12.0, MagneticEdgeFarDist: 16.0, FadeStartDist: 15.0, WarningFadeStartDist: 5.0, MagneticEdgeOffsetMultiplierNear: 3.0, MinScale: 0.4, DisappearDist: 20.0, WarningDisappearDist: 8.0, MaxScale: 1.2 } in Kingston.<br/>
		/// </remarks>
		IUIGrenadeConfiguration GrenadeCfg
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ObjectiveIconCfg: 'UIObjectiveIconConfig' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Kingston, Tunguska.<br/>
		/// Default: { TextAlpha: 1.0, DistanceOffsetY: 45.0, LabelOffsetY: 67.0, HealthOffsetY: -40.0, HealthIconOffsetY: 0.0, HealthTextPadding: 0.0, StageIconOffsetY: -40.0, LookAtFadeInStep: 0.334, LookAtFadeOutStep: 0.1, LookAtGradientFadeInStep: 0.05, LookAtGradientFadeOutStep: 0.02, LabelAndDistanceGradientOpacity: 0.3, LabelAndDistanceGradientOffset: 55.0, LabelAndDistanceGradientSize: { x: 1000.0, y: 300.0 }, CapturePulseRate: 1.0, CapturePulseStrength: 0.6, CapturePulseAlphaModifier: 1.0, NoSquadOrderAlpha: 0.3, IconGradientOpacity: 0.15, IconGradientScale: 1.0, HealthNeutralTextColor: true } in Casablanca, { LabelAndDistanceGradientSize: { X: 1000.0, Y: 300.0 }, LabelOffsetY: 67.0, IconGradientScale: 1.0, IconGradientOpacity: 0.15, DistanceOffsetY: 45.0, LabelAndDistanceGradientOffset: 55.0, LookAtFadeInStep: 0.334, NoSquadOrderAlpha: 0.3, TextAlpha: 1.0, LookAtGradientFadeOutStep: 0.02, CapturePulseAlphaModifier: 1.0, HealthTextPadding: 0.0, LookAtGradientFadeInStep: 0.05, LookAtFadeOutStep: 0.1, HealthOffsetY: -40.0, CapturePulseStrength: 0.6, CapturePulseRate: 1.0, HealthIconOffsetY: 0.0, StageIconOffsetY: -40.0, LabelAndDistanceGradientOpacity: 0.3, HealthNeutralTextColor: true } in Kingston, { CaptureBackgroundColorModifier: 0.4, CaptureBackgroundAlphaModifier: 1.0, CaptureForegroundColorModifier: 1.0, CaptureForegroundAlphaModifier: 1.0, CapturePulseRate: 1.0, CapturePulseStrength: 0.6, CapturePulseAlphaModifier: 1.0 } in Tunguska.<br/>
		/// </remarks>
		IUIObjectiveIconConfig ObjectiveIconCfg
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultPingMarkerCfg: 'UIPingMarkerConfiguration' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IUIPingMarkerConfiguration? DefaultPingMarkerCfg
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DakarPingMarkerCfg: 'UIPingMarkerConfiguration' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IUIPingMarkerConfiguration? DakarPingMarkerCfg
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MapFont: 'UIElementFontStyle' in Casablanca, Havana, PVZGW1, Tunguska, Warsaw, 'RimeFontStyle' in Kingston.<br/>
		/// Flags: none in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		MapFontUnion MapFont
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MapEffect: 'UIElementFontEffect' in Casablanca, Tunguska, 'RimeFontEffect' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		MapEffectUnion MapEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HudFont: 'UIElementFontStyle' in Casablanca, Havana, PVZGW1, Tunguska, Warsaw, 'RimeFontStyle' in Kingston.<br/>
		/// Flags: none in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		HudFontUnion HudFont
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HudEffect: 'UIElementFontEffect' in Casablanca, Tunguska, 'RimeFontEffect' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		HudEffectUnion HudEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OcclusionFadeEnabled: 'Boolean' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: false in Casablanca, Kingston.<br/>
		/// </remarks>
		bool OcclusionFadeEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowAIWorldPlayerIcons: 'Boolean' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: false in Casablanca, Kingston.<br/>
		/// </remarks>
		bool AllowAIWorldPlayerIcons
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinVerticalDistanceToCheckAboveBelow: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 2.5 in Glacier, Kingston.<br/>
		/// </remarks>
		float MinVerticalDistanceToCheckAboveBelow
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NametagCfg: 'UINametagConfiguration' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IUINametagConfiguration? NametagCfg
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SPNametagCfg: 'UINametagConfiguration' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IUINametagConfiguration? SPNametagCfg
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SPFriendlyFireNameDisplayDuration: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 2.5 in Havana.<br/>
		/// </remarks>
		float SPFriendlyFireNameDisplayDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HudButtonPromptFont: 'UIElementFontStyle' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IUIElementFontStyle? HudButtonPromptFont
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ObjHudIconOffset_Dist: 'Vec2' in Havana.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Havana.<br/>
		/// Default: { x: 0.0, y: 32.0 } in Havana.<br/>
		/// </remarks>
		IVec2 ObjHudIconOffset_Dist
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ObjHudIconOffset_Dist_Interacting: 'Vec2' in Havana.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Havana.<br/>
		/// Default: { x: 0.0, y: 42.0 } in Havana.<br/>
		/// </remarks>
		IVec2 ObjHudIconOffset_Dist_Interacting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ObjHudIconOffset_Label: 'Vec2' in Havana.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Havana.<br/>
		/// Default: { x: 0.0, y: 32.0 } in Havana.<br/>
		/// </remarks>
		IVec2 ObjHudIconOffset_Label
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ObjHudIconOffset_Label_Interacting: 'Vec2' in Havana.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Havana.<br/>
		/// Default: { x: 0.0, y: 42.0 } in Havana.<br/>
		/// </remarks>
		IVec2 ObjHudIconOffset_Label_Interacting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ObjHudIconOffset_Label_IfDist: 'Vec2' in Havana.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Havana.<br/>
		/// Default: { x: 0.0, y: 16.0 } in Havana.<br/>
		/// </remarks>
		IVec2 ObjHudIconOffset_Label_IfDist
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ObjHudIconOrderLabelOffset: 'Vec2' in Havana.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Havana.<br/>
		/// Default: { x: 0.0, y: -32.0 } in Havana.<br/>
		/// </remarks>
		IVec2 ObjHudIconOrderLabelOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpectatorCustomTeamColorList: 'UIElementColor[]' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IList<IUIElementColor> SpectatorCustomTeamColorList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xfe7b4a66: '_type_0x05cd773e' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		I_type_0x05cd773e? _field_0xfe7b4a66
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xc483ac94: 'Float32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 1.0 in Kingston.<br/>
		/// </remarks>
		float _field_0xc483ac94
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x3e4d7cd4: '_type_0x57553d10' in Kingston.<br/>
		/// Flags: Blittable in Kingston.<br/>
		/// Default: { _field_0x7d59b9b4: { _field_0xb6d6f480: true, CapturePointIconsEnabled: true, _field_0x163d1ad3: true, VehicleIconsEnabled: true, _field_0xdb1d7920: true, _field_0xa3b981df: true, PlayerIconsEnabled: true, MiscIconsEnabled: true }, _field_0x2494621d: { MiscIconsEnabled: true, VehicleIconsEnabled: true, CapturePointIconsEnabled: true, _field_0xa3b981df: true, PlayerIconsEnabled: true } } in Kingston.<br/>
		/// </remarks>
		I_type_0x57553d10 _field_0x3e4d7cd4
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xcaedff03: '_type_0x220da7e2' in Kingston.<br/>
		/// Flags: Blittable in Kingston.<br/>
		/// Default: { VehicleIconsEnabled: true, GrenadeIconsEnabled: true, TrackPlayerIconsEnabled: true, ResupplyIconsEnabled: true, ProjectileIconsEnabled: true, PlayerIconsEnabled: true, VehicleInteractionIconsEnabled: true, InteractionIconsEnabled: true, PickupIconsEnabled: true, ReconstructionIconsEnabled: true } in Kingston.<br/>
		/// </remarks>
		I_type_0x220da7e2 _field_0xcaedff03
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
