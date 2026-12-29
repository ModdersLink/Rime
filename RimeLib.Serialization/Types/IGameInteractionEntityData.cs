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
	/// GameInteractionEntityData, declared in Casablanca, DAI, Genesis, Havana, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, DAI, Genesis, Havana, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IGameInteractionEntityData :
		IInteractionEntityData
	{
		/// <summary>
		/// The type of GameInteractionEntityData.InputAction, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Casablanca, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark.<br/>
		/// EntryInputAction: 'EntryInputAction' from Kingston.<br/>
		/// EntryInputActionEnum: 'EntryInputActionEnum' from NFS12, Venice.<br/>
		/// </remarks>
		public union InputActionUnion(int, EntryInputAction, EntryInputActionEnum);

		/// <remarks>
		/// DelayBetweenUses: 'Float32' in Casablanca, DAI, Genesis, Havana, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Genesis, Havana, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Default: 0.0 in Casablanca, DAI, Genesis, Havana, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float DelayBetweenUses
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeToKeepAlive: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 0.25 in Casablanca, Kingston.<br/>
		/// </remarks>
		float TimeToKeepAlive
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TeamId: 'TeamId' in Casablanca, Genesis, Havana, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Genesis, Havana, Jupiter, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, none in NFS12, Venice.<br/>
		/// Default: 0 in Casablanca, Genesis, Havana, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		TeamId TeamId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpectatorTeamId: 'TeamId' in Casablanca, Genesis, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Genesis, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark.<br/>
		/// Default: 0 in Casablanca, Genesis, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		TeamId SpectatorTeamId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputAction: 'Int32' in Casablanca, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, 'EntryInputAction' in Kingston, 'EntryInputActionEnum' in NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Genesis, Havana, Jupiter, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, none in NFS12, Venice.<br/>
		/// Default: 1573615674 in Casablanca, Genesis, Havana, Jupiter, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, 35 in NFS12, Venice.<br/>
		/// </remarks>
		InputActionUnion InputAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HoldToInteractTime: 'Float32' in Casablanca, DAI, Genesis, Havana, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Genesis, Havana, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Default: 0.0 in Casablanca, DAI, Genesis, Havana, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float HoldToInteractTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractionEntityType: 'InteractionEntityType' in Casablanca, Genesis, Havana, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Genesis, Havana, Jupiter, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, none in NFS12, Venice.<br/>
		/// Default: 0 in Casablanca, Genesis, Havana, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		InteractionEntityType InteractionEntityType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractionStringId: 'LocalizedStringId' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		ILocalizedStringId? InteractionStringId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractionSid: 'CString' in Casablanca, Genesis, Havana, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Casablanca, Genesis, Havana, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Default: "" in Casablanca, Genesis, Havana, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		string InteractionSid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Blink: 'BlinkType' in Casablanca, Genesis, Jupiter, Kingston, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Genesis, Jupiter, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, none in Venice.<br/>
		/// Default: 0 in Casablanca, Genesis, Jupiter, Kingston, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		BlinkType Blink
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractingStringId: 'LocalizedStringId' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		ILocalizedStringId? InteractingStringId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractingSid: 'CString' in Casablanca, Genesis, Havana, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Casablanca, Genesis, Havana, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Default: "" in Casablanca, Genesis, Havana, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		string InteractingSid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NameStringId: 'LocalizedStringId' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		ILocalizedStringId? NameStringId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NameSid: 'CString' in Casablanca, Genesis, Havana, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Casablanca, Genesis, Havana, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Default: "" in Casablanca, Genesis, Havana, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		string NameSid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractionVerticalOffset: 'Float32' in Casablanca, DAI, Genesis, Havana, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Genesis, Havana, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Default: 0.0 in Casablanca, DAI, Genesis, Havana, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float InteractionVerticalOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FriendlyTextStringId: 'LocalizedStringId' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		ILocalizedStringId? FriendlyTextStringId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FriendlyTextSid: 'CString' in Casablanca, Genesis, Havana, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Casablanca, Genesis, Havana, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Default: "" in Casablanca, Genesis, Havana, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		string FriendlyTextSid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnemyTextStringId: 'LocalizedStringId' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		ILocalizedStringId? EnemyTextStringId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnemyTextSid: 'CString' in Casablanca, Genesis, Havana, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Casablanca, Genesis, Havana, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Default: "" in Casablanca, Genesis, Havana, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		string EnemyTextSid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CapturepointVerticalOffset: 'Float32' in Casablanca, Genesis, Havana, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Genesis, Havana, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Default: 0.0 in Casablanca, Genesis, Havana, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float CapturepointVerticalOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ArtilleryIconBlinkRate: 'Float32' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: 0.5 in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		float ArtilleryIconBlinkRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AirborneIconBlinkRate: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 0.5 in Casablanca, Kingston.<br/>
		/// </remarks>
		float AirborneIconBlinkRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AirborneBombState: 'Int32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 0 in Casablanca, Kingston.<br/>
		/// </remarks>
		int AirborneBombState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AirborneIconAlpha: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 1.0 in Casablanca, Kingston.<br/>
		/// </remarks>
		float AirborneIconAlpha
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IconName: 'CString' in Casablanca, Genesis, Havana, Jupiter, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Casablanca, Genesis, Havana, Jupiter, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark.<br/>
		/// Default: "interaction.default" in Casablanca, Kingston, "" in Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		string IconName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IconBehavior: 'UIWorldIconBehavior' in Casablanca, Genesis, Havana, Jupiter, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark.<br/>
		/// Flags: none in Casablanca, Genesis, Havana, Jupiter, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IUIWorldIconBehavior? IconBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TacticalRadius: 'Float32' in Casablanca, Genesis, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Genesis, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark.<br/>
		/// Default: 0.0 in Casablanca, Genesis, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float TacticalRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LicensesNeeded: 'CString[]' in Casablanca, Kingston, Tunguska, Warsaw.<br/>
		/// Flags: none in Casablanca, Kingston, Tunguska, Warsaw.<br/>
		/// </remarks>
		IList<string> LicensesNeeded
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConsumablesDisabling: 'CString[]' in Casablanca, Tunguska, Warsaw.<br/>
		/// Flags: none in Casablanca, Tunguska, Warsaw.<br/>
		/// </remarks>
		IList<string> ConsumablesDisabling
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConsumablesNeeded: 'CString[]' in Casablanca, Tunguska.<br/>
		/// Flags: none in Casablanca, Tunguska.<br/>
		/// </remarks>
		IList<string> ConsumablesNeeded
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShrinkSnap: 'Boolean' in Casablanca, Genesis, Havana, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Genesis, Havana, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Default: false in Casablanca, Genesis, Havana, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool ShrinkSnap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShowAsCapturePoint: 'Boolean' in Casablanca, Genesis, Havana, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Genesis, Havana, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Default: false in Casablanca, Genesis, Havana, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool ShowAsCapturePoint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FriendlyInteractionEnabled: 'Boolean' in Casablanca, Genesis, Havana, Jupiter, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Genesis, Havana, Jupiter, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark.<br/>
		/// Default: true in Casablanca, Genesis, Havana, Jupiter, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool FriendlyInteractionEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnemyInteractionEnabled: 'Boolean' in Casablanca, Genesis, Havana, Jupiter, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Genesis, Havana, Jupiter, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark.<br/>
		/// Default: true in Casablanca, Genesis, Havana, Jupiter, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool EnemyInteractionEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsArtilleryAvailable: 'Boolean' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: false in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		bool IsArtilleryAvailable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsAirborne: 'Boolean' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: false in Casablanca, Kingston.<br/>
		/// </remarks>
		bool IsAirborne
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisplayUseTeamInteractionEnabled: 'Boolean' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: false in Casablanca, Kingston.<br/>
		/// </remarks>
		bool DisplayUseTeamInteractionEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseCustomIcon: 'Boolean' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: false in Casablanca, Kingston.<br/>
		/// </remarks>
		bool UseCustomIcon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceSnap: 'Boolean' in Casablanca, Genesis, Havana, Jupiter, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Genesis, Havana, Jupiter, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark.<br/>
		/// Default: false in Casablanca, Genesis, Havana, Jupiter, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool ForceSnap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IconVisible: 'Boolean' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: true in Casablanca, Kingston.<br/>
		/// </remarks>
		bool IconVisible
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinHoldToInteractTime: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0.0 in Havana.<br/>
		/// </remarks>
		float MinHoldToInteractTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GamepadHoldToInteractTime: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0.2 in Havana.<br/>
		/// </remarks>
		float GamepadHoldToInteractTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OffsetFromCenter: 'Vec2' in Havana.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Havana.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Havana.<br/>
		/// </remarks>
		IVec2 OffsetFromCenter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxPlayersHelping: 'Int32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0 in Havana.<br/>
		/// </remarks>
		int MaxPlayersHelping
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeLeftToInteract: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0.0 in Havana.<br/>
		/// </remarks>
		float TimeLeftToInteract
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeLeftToInteractScreenOffset: 'Vec2' in Havana.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Havana.<br/>
		/// Default: { x: 0.0, y: -38.0 } in Havana.<br/>
		/// </remarks>
		IVec2 TimeLeftToInteractScreenOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeLeftToInteractScreenOffset_Interacting: 'Vec2' in Havana.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Havana.<br/>
		/// Default: { x: 0.0, y: -70.0 } in Havana.<br/>
		/// </remarks>
		IVec2 TimeLeftToInteractScreenOffset_Interacting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeLeftToInteractOrderVerticalOffset: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: -32.0 in Havana.<br/>
		/// </remarks>
		float TimeLeftToInteractOrderVerticalOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeLeftToInteractOrderVerticalOffset_Interacting: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: -46.0 in Havana.<br/>
		/// </remarks>
		float TimeLeftToInteractOrderVerticalOffset_Interacting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractionPixelOffset: 'Vec2' in Havana.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Havana.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Havana.<br/>
		/// </remarks>
		IVec2 InteractionPixelOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HoldTimeout: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0.1 in Havana.<br/>
		/// </remarks>
		float HoldTimeout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UIOwnerTeamId: 'TeamId' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0 in Havana.<br/>
		/// </remarks>
		TeamId UIOwnerTeamId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractionKey: 'CString' in Havana.<br/>
		/// Flags: LayoutImmutable in Havana.<br/>
		/// Default: "" in Havana.<br/>
		/// </remarks>
		string InteractionKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SatelliteMapIconPixelOffset: 'Vec2' in Havana.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Havana.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Havana.<br/>
		/// </remarks>
		IVec2 SatelliteMapIconPixelOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseScreenSpace: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: false in Havana.<br/>
		/// </remarks>
		bool UseScreenSpace
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowUseInWater: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: true in Havana.<br/>
		/// </remarks>
		bool AllowUseInWater
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowInterruption: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: true in Havana.<br/>
		/// </remarks>
		bool AllowInterruption
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShowTimeLeftToInteract: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: false in Havana.<br/>
		/// </remarks>
		bool ShowTimeLeftToInteract
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FilterOcclusionTest: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: false in Havana.<br/>
		/// </remarks>
		bool FilterOcclusionTest
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseHighPrecisionTransformGhosting: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: false in Havana.<br/>
		/// </remarks>
		bool UseHighPrecisionTransformGhosting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnlyAllowOneInteractionAtATime: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: false in Havana.<br/>
		/// </remarks>
		bool OnlyAllowOneInteractionAtATime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowFromVehicle: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: true in Havana.<br/>
		/// </remarks>
		bool AllowFromVehicle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawInteractionSid: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: true in Havana.<br/>
		/// </remarks>
		bool DrawInteractionSid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseUIOwnerTeamId: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: false in Havana.<br/>
		/// </remarks>
		bool UseUIOwnerTeamId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShowHintIfOccluded: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: true in Havana.<br/>
		/// </remarks>
		bool ShowHintIfOccluded
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HideHintIfZooming: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: true in Havana.<br/>
		/// </remarks>
		bool HideHintIfZooming
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawInteractionProgress: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: false in Havana.<br/>
		/// </remarks>
		bool DrawInteractionProgress
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InterruptOnDeath: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: false in Havana.<br/>
		/// </remarks>
		bool InterruptOnDeath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnInteractionSendDelay: 'Float32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: 0.0 in NFS12.<br/>
		/// </remarks>
		float OnInteractionSendDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
