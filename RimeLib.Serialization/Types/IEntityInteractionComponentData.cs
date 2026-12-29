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
	/// EntityInteractionComponentData, declared in Casablanca, DAI, Glacier, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, DAI, Glacier, Havana, Kingston, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IEntityInteractionComponentData :
		IGameComponentData,
		IComponentData
	{
		/// <summary>
		/// The type of EntityInteractionComponentData.IsInteracting, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBoolChannelData?: 'BoolChannelData' from Casablanca.<br/>
		/// IMotionMachinePublicBoolChannelData?: 'MotionMachinePublicBoolChannelData' from Glacier.<br/>
		/// ICharacterStatePublicBoolChannelData?: 'CharacterStatePublicBoolChannelData' from Kingston.<br/>
		/// </remarks>
		public union IsInteractingUnion(IBoolChannelData?, IMotionMachinePublicBoolChannelData?, ICharacterStatePublicBoolChannelData?);

		/// <summary>
		/// The type of EntityInteractionComponentData.SoldierInteractInputAction, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from DAI.<br/>
		/// EntryInputActionEnum: 'EntryInputActionEnum' from MOHW, Venice.<br/>
		/// </remarks>
		public union SoldierInteractInputActionUnion(int, EntryInputActionEnum);

		/// <summary>
		/// The type of EntityInteractionComponentData.BlockInteractions, which differs between games.
		/// </summary>
		/// <remarks>
		/// IMotionMachinePublicBoolChannelData?: 'MotionMachinePublicBoolChannelData' from Glacier.<br/>
		/// ICharacterStatePublicBoolChannelData?: 'CharacterStatePublicBoolChannelData' from Kingston.<br/>
		/// </remarks>
		public union BlockInteractionsUnion(IMotionMachinePublicBoolChannelData?, ICharacterStatePublicBoolChannelData?);

		/// <remarks>
		/// Interactions: 'InteractionData[]' in Casablanca, Glacier, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Casablanca, Glacier, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IList<IInteractionData?> Interactions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsInteracting: 'BoolChannelData' in Casablanca, 'MotionMachinePublicBoolChannelData' in Glacier, 'CharacterStatePublicBoolChannelData' in Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		IsInteractingUnion IsInteracting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsInteractingAndSameAsReload: 'BoolChannelData' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IBoolChannelData? IsInteractingAndSameAsReload
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PickupRadius: 'Float32' in DAI, MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, MOHW, Venice.<br/>
		/// Default: 3.0 in DAI, Venice.<br/>
		/// </remarks>
		float PickupRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxAmmoPickupTimer: 'Float32' in DAI, MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, MOHW, Venice.<br/>
		/// Default: 0.5 in DAI, Venice.<br/>
		/// </remarks>
		float MaxAmmoPickupTimer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxAmmoCrateTimer: 'Float32' in DAI, MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, MOHW, Venice.<br/>
		/// Default: 0.5 in DAI, Venice.<br/>
		/// </remarks>
		float MaxAmmoCrateTimer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SoldierInteractRadius: 'Float32' in DAI, MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, MOHW, Venice.<br/>
		/// Default: 3.0 in DAI, Venice.<br/>
		/// </remarks>
		float SoldierInteractRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxLookAtAngle: 'Float32' in DAI, MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, MOHW, Venice.<br/>
		/// Default: 20.0 in DAI, Venice.<br/>
		/// </remarks>
		float MaxLookAtAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SoldierInteractInputAction: 'Int32' in DAI, 'EntryInputActionEnum' in MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, none in MOHW, Venice.<br/>
		/// Default: 1573615674 in DAI, 35 in Venice.<br/>
		/// </remarks>
		SoldierInteractInputActionUnion SoldierInteractInputAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistanceToAngleWeighting: 'Float32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0.5 in DAI.<br/>
		/// </remarks>
		float DistanceToAngleWeighting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistancePower: 'Float32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 1.0 in DAI.<br/>
		/// </remarks>
		float DistancePower
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnglePower: 'Float32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 1.0 in DAI.<br/>
		/// </remarks>
		float AnglePower
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Stickiness: 'Float32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0.0 in DAI.<br/>
		/// </remarks>
		float Stickiness
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaximumRange: 'BWRange' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IBWRange? MaximumRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowInteractionWithSoldiers: 'Boolean' in DAI, MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, MOHW, Venice.<br/>
		/// Default: false in DAI, Venice.<br/>
		/// </remarks>
		bool AllowInteractionWithSoldiers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnlyAllowInteractionWithManDownSoldiers: 'Boolean' in DAI, MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, MOHW, Venice.<br/>
		/// Default: true in DAI, Venice.<br/>
		/// </remarks>
		bool OnlyAllowInteractionWithManDownSoldiers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractWithTypes: 'InteractionTypesData' in DAI, MOHW, Venice.<br/>
		/// Flags: Blittable in DAI, none in MOHW, Venice.<br/>
		/// Default: { InteractionEntity: true, PickupEntity: true, AmmoCrateEntity: true, VehicleEntity: true, ExplosionPackEntity: true, SoldierEntity: true } in DAI, Venice.<br/>
		/// </remarks>
		IInteractionTypesData InteractWithTypes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CanInteract: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: true in DAI.<br/>
		/// </remarks>
		bool CanInteract
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistanceWeightingCurve: 'FloatCurve' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IFloatCurve? DistanceWeightingCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockInteractions: 'MotionMachinePublicBoolChannelData' in Glacier, 'CharacterStatePublicBoolChannelData' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		BlockInteractionsUnion BlockInteractions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AngleWeightingCurve: 'FloatCurve' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IFloatCurve? AngleWeightingCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CableInteractionType: 'InteractionTypeRef' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { Value: 0 } in Glacier.<br/>
		/// </remarks>
		IInteractionTypeRef CableInteractionType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnterVehicleInteractionType: 'InteractionTypeRef' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { Value: 0 } in Glacier.<br/>
		/// </remarks>
		IInteractionTypeRef EnterVehicleInteractionType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxResupplyInteractionRadius: 'Float32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		float MaxResupplyInteractionRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinResupplyActivatingTimer: 'Float32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		float MinResupplyActivatingTimer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SoldierInteractionDelayTimer: 'Float32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		float SoldierInteractionDelayTimer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StickySoldierInteractions: 'Boolean' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		bool StickySoldierInteractions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SoldierInteractionRules: 'SolderInteractionRulesEnum' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		SolderInteractionRulesEnum SoldierInteractionRules
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
