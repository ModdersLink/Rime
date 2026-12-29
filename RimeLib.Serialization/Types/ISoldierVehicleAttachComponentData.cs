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
	/// SoldierVehicleAttachComponentData, declared in Casablanca, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Kingston.<br/>
	/// </remarks>
	public interface ISoldierVehicleAttachComponentData :
		IGameComponentData
	{
		/// <summary>
		/// The type of SoldierVehicleAttachComponentData.ActivateVehicleTransition, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBoolChannelData?: 'BoolChannelData' from Casablanca.<br/>
		/// ICharacterStatePublicBoolChannelData?: 'CharacterStatePublicBoolChannelData' from Kingston.<br/>
		/// </remarks>
		public union ActivateVehicleTransitionUnion(IBoolChannelData?, ICharacterStatePublicBoolChannelData?);

		/// <summary>
		/// The type of SoldierVehicleAttachComponentData.ActivateDirectVehicleTransition, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBoolChannelData?: 'BoolChannelData' from Casablanca.<br/>
		/// ICharacterStatePublicBoolChannelData?: 'CharacterStatePublicBoolChannelData' from Kingston.<br/>
		/// </remarks>
		public union ActivateDirectVehicleTransitionUnion(IBoolChannelData?, ICharacterStatePublicBoolChannelData?);

		/// <summary>
		/// The type of SoldierVehicleAttachComponentData.ActivateExitTransition, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBoolChannelData?: 'BoolChannelData' from Casablanca.<br/>
		/// ICharacterStatePublicBoolChannelData?: 'CharacterStatePublicBoolChannelData' from Kingston.<br/>
		/// </remarks>
		public union ActivateExitTransitionUnion(IBoolChannelData?, ICharacterStatePublicBoolChannelData?);

		/// <summary>
		/// The type of SoldierVehicleAttachComponentData.ActivateDirectTransitionInToVehicle, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBoolChannelData?: 'BoolChannelData' from Casablanca.<br/>
		/// ICharacterStatePublicBoolChannelData?: 'CharacterStatePublicBoolChannelData' from Kingston.<br/>
		/// </remarks>
		public union ActivateDirectTransitionInToVehicleUnion(IBoolChannelData?, ICharacterStatePublicBoolChannelData?);

		/// <summary>
		/// The type of SoldierVehicleAttachComponentData.ActivateDirectTransitionOutFromVehicle, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBoolChannelData?: 'BoolChannelData' from Casablanca.<br/>
		/// ICharacterStatePublicBoolChannelData?: 'CharacterStatePublicBoolChannelData' from Kingston.<br/>
		/// </remarks>
		public union ActivateDirectTransitionOutFromVehicleUnion(IBoolChannelData?, ICharacterStatePublicBoolChannelData?);

		/// <summary>
		/// The type of SoldierVehicleAttachComponentData.CurrentEntryIndex, which differs between games.
		/// </summary>
		/// <remarks>
		/// IIntChannelData?: 'IntChannelData' from Casablanca.<br/>
		/// ICharacterStatePublicIntChannelData?: 'CharacterStatePublicIntChannelData' from Kingston.<br/>
		/// </remarks>
		public union CurrentEntryIndexUnion(IIntChannelData?, ICharacterStatePublicIntChannelData?);

		/// <summary>
		/// The type of SoldierVehicleAttachComponentData.LastEntryIndex, which differs between games.
		/// </summary>
		/// <remarks>
		/// IIntChannelData?: 'IntChannelData' from Casablanca.<br/>
		/// ICharacterStatePublicIntChannelData?: 'CharacterStatePublicIntChannelData' from Kingston.<br/>
		/// </remarks>
		public union LastEntryIndexUnion(IIntChannelData?, ICharacterStatePublicIntChannelData?);

		/// <summary>
		/// The type of SoldierVehicleAttachComponentData.VehicleType, which differs between games.
		/// </summary>
		/// <remarks>
		/// IIntChannelData?: 'IntChannelData' from Casablanca.<br/>
		/// ICharacterStatePublicIntChannelData?: 'CharacterStatePublicIntChannelData' from Kingston.<br/>
		/// </remarks>
		public union VehicleTypeUnion(IIntChannelData?, ICharacterStatePublicIntChannelData?);

		/// <summary>
		/// The type of SoldierVehicleAttachComponentData.CurrentSeatType, which differs between games.
		/// </summary>
		/// <remarks>
		/// IIntChannelData?: 'IntChannelData' from Casablanca.<br/>
		/// ICharacterStatePublicIntChannelData?: 'CharacterStatePublicIntChannelData' from Kingston.<br/>
		/// </remarks>
		public union CurrentSeatTypeUnion(IIntChannelData?, ICharacterStatePublicIntChannelData?);

		/// <summary>
		/// The type of SoldierVehicleAttachComponentData.LastSeatType, which differs between games.
		/// </summary>
		/// <remarks>
		/// IIntChannelData?: 'IntChannelData' from Casablanca.<br/>
		/// ICharacterStatePublicIntChannelData?: 'CharacterStatePublicIntChannelData' from Kingston.<br/>
		/// </remarks>
		public union LastSeatTypeUnion(IIntChannelData?, ICharacterStatePublicIntChannelData?);

		/// <summary>
		/// The type of SoldierVehicleAttachComponentData.SpecialMoves, which differs between games.
		/// </summary>
		/// <remarks>
		/// IIntChannelData?: 'IntChannelData' from Casablanca.<br/>
		/// ICharacterStatePublicIntChannelData?: 'CharacterStatePublicIntChannelData' from Kingston.<br/>
		/// </remarks>
		public union SpecialMovesUnion(IIntChannelData?, ICharacterStatePublicIntChannelData?);

		/// <summary>
		/// The type of SoldierVehicleAttachComponentData.VehicleEnterDirection, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFloatChannelData?: 'FloatChannelData' from Casablanca.<br/>
		/// ICharacterStatePublicFloatChannelData?: 'CharacterStatePublicFloatChannelData' from Kingston.<br/>
		/// </remarks>
		public union VehicleEnterDirectionUnion(IFloatChannelData?, ICharacterStatePublicFloatChannelData?);

		/// <summary>
		/// The type of SoldierVehicleAttachComponentData.VehicleEnterDirectionRelativeVehicle, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFloatChannelData?: 'FloatChannelData' from Casablanca.<br/>
		/// ICharacterStatePublicFloatChannelData?: 'CharacterStatePublicFloatChannelData' from Kingston.<br/>
		/// </remarks>
		public union VehicleEnterDirectionRelativeVehicleUnion(IFloatChannelData?, ICharacterStatePublicFloatChannelData?);

		/// <summary>
		/// The type of SoldierVehicleAttachComponentData.AlignTransformRoot, which differs between games.
		/// </summary>
		/// <remarks>
		/// ITransformChannelData?: 'TransformChannelData' from Casablanca.<br/>
		/// ICharacterStatePublicTransformChannelData?: 'CharacterStatePublicTransformChannelData' from Kingston.<br/>
		/// </remarks>
		public union AlignTransformRootUnion(ITransformChannelData?, ICharacterStatePublicTransformChannelData?);

		/// <summary>
		/// The type of SoldierVehicleAttachComponentData.AlignTransformCurrentEntry, which differs between games.
		/// </summary>
		/// <remarks>
		/// ITransformChannelData?: 'TransformChannelData' from Casablanca.<br/>
		/// ICharacterStatePublicTransformChannelData?: 'CharacterStatePublicTransformChannelData' from Kingston.<br/>
		/// </remarks>
		public union AlignTransformCurrentEntryUnion(ITransformChannelData?, ICharacterStatePublicTransformChannelData?);

		/// <summary>
		/// The type of SoldierVehicleAttachComponentData.AlignTransformLastEntry, which differs between games.
		/// </summary>
		/// <remarks>
		/// ITransformChannelData?: 'TransformChannelData' from Casablanca.<br/>
		/// ICharacterStatePublicTransformChannelData?: 'CharacterStatePublicTransformChannelData' from Kingston.<br/>
		/// </remarks>
		public union AlignTransformLastEntryUnion(ITransformChannelData?, ICharacterStatePublicTransformChannelData?);

		/// <summary>
		/// The type of SoldierVehicleAttachComponentData.IsInVehicle, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBoolChannelData?: 'BoolChannelData' from Casablanca.<br/>
		/// ICharacterStatePublicBoolChannelData?: 'CharacterStatePublicBoolChannelData' from Kingston.<br/>
		/// </remarks>
		public union IsInVehicleUnion(IBoolChannelData?, ICharacterStatePublicBoolChannelData?);

		/// <summary>
		/// The type of SoldierVehicleAttachComponentData.InVehicleTransition, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBoolChannelData?: 'BoolChannelData' from Casablanca.<br/>
		/// ICharacterStatePublicBoolChannelData?: 'CharacterStatePublicBoolChannelData' from Kingston.<br/>
		/// </remarks>
		public union InVehicleTransitionUnion(IBoolChannelData?, ICharacterStatePublicBoolChannelData?);

		/// <summary>
		/// The type of SoldierVehicleAttachComponentData.InVehicleExitTransition, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBoolChannelData?: 'BoolChannelData' from Casablanca.<br/>
		/// ICharacterStatePublicBoolChannelData?: 'CharacterStatePublicBoolChannelData' from Kingston.<br/>
		/// </remarks>
		public union InVehicleExitTransitionUnion(IBoolChannelData?, ICharacterStatePublicBoolChannelData?);

		/// <summary>
		/// The type of SoldierVehicleAttachComponentData.EnableDrivingInputDuringTransition, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBoolChannelData?: 'BoolChannelData' from Casablanca.<br/>
		/// ICharacterStatePublicBoolChannelData?: 'CharacterStatePublicBoolChannelData' from Kingston.<br/>
		/// </remarks>
		public union EnableDrivingInputDuringTransitionUnion(IBoolChannelData?, ICharacterStatePublicBoolChannelData?);

		/// <summary>
		/// The type of SoldierVehicleAttachComponentData.AlignIndex, which differs between games.
		/// </summary>
		/// <remarks>
		/// IIntChannelData?: 'IntChannelData' from Casablanca.<br/>
		/// ICharacterStatePublicIntChannelData?: 'CharacterStatePublicIntChannelData' from Kingston.<br/>
		/// </remarks>
		public union AlignIndexUnion(IIntChannelData?, ICharacterStatePublicIntChannelData?);

		/// <summary>
		/// The type of SoldierVehicleAttachComponentData.RotationWeight, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFloatChannelData?: 'FloatChannelData' from Casablanca.<br/>
		/// ICharacterStatePublicFloatChannelData?: 'CharacterStatePublicFloatChannelData' from Kingston.<br/>
		/// </remarks>
		public union RotationWeightUnion(IFloatChannelData?, ICharacterStatePublicFloatChannelData?);

		/// <summary>
		/// The type of SoldierVehicleAttachComponentData.TranslationWeight, which differs between games.
		/// </summary>
		/// <remarks>
		/// IVec3ChannelData?: 'Vec3ChannelData' from Casablanca.<br/>
		/// ICharacterStatePublicVec3ChannelData?: 'CharacterStatePublicVec3ChannelData' from Kingston.<br/>
		/// </remarks>
		public union TranslationWeightUnion(IVec3ChannelData?, ICharacterStatePublicVec3ChannelData?);

		/// <summary>
		/// The type of SoldierVehicleAttachComponentData.PhysicsTransform, which differs between games.
		/// </summary>
		/// <remarks>
		/// ITransformChannelData?: 'TransformChannelData' from Casablanca.<br/>
		/// ICharacterStatePublicTransformChannelData?: 'CharacterStatePublicTransformChannelData' from Kingston.<br/>
		/// </remarks>
		public union PhysicsTransformUnion(ITransformChannelData?, ICharacterStatePublicTransformChannelData?);

		/// <summary>
		/// The type of SoldierVehicleAttachComponentData.ConnectTransform, which differs between games.
		/// </summary>
		/// <remarks>
		/// ITransformChannelData?: 'TransformChannelData' from Casablanca.<br/>
		/// ICharacterStatePublicTransformChannelData?: 'CharacterStatePublicTransformChannelData' from Kingston.<br/>
		/// </remarks>
		public union ConnectTransformUnion(ITransformChannelData?, ICharacterStatePublicTransformChannelData?);

		/// <remarks>
		/// ReadAnt: 'ANTReadBinding' in Casablanca.<br/>
		/// Flags: Blittable in Casablanca.<br/>
		/// Default: { InVehicleNode: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InVehicleTransitionNode: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InVehicleExitNode: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ExitVehicleAttachEnabled: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, VehicleAlignIndex: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Casablanca.<br/>
		/// </remarks>
		IANTReadBinding ReadAnt
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CommonAnt: 'CommonANTBinding' in Casablanca.<br/>
		/// Flags: Blittable in Casablanca.<br/>
		/// Default: { TriggerEnter: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TriggerExit: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InVehicle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InOpenEntry: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, VehicleEntryIndex: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, VehiclePreviousEntryIndex: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, VehicleEntryIndexUpdated: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SpawnedInVehicle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, VehicleFire: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, VehicleEnterDirection: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, VehicleEnterDirectionRelativeVehicle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, VehicleEntryForceX: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, VehicleEntryForceY: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, VehicleEntryForceZ: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Casablanca.<br/>
		/// </remarks>
		ICommonANTBinding CommonAnt
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActivateVehicleTransition: 'BoolChannelData' in Casablanca, 'CharacterStatePublicBoolChannelData' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		ActivateVehicleTransitionUnion ActivateVehicleTransition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActivateDirectVehicleTransition: 'BoolChannelData' in Casablanca, 'CharacterStatePublicBoolChannelData' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		ActivateDirectVehicleTransitionUnion ActivateDirectVehicleTransition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActivateExitTransition: 'BoolChannelData' in Casablanca, 'CharacterStatePublicBoolChannelData' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		ActivateExitTransitionUnion ActivateExitTransition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActivateDirectTransitionInToVehicle: 'BoolChannelData' in Casablanca, 'CharacterStatePublicBoolChannelData' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		ActivateDirectTransitionInToVehicleUnion ActivateDirectTransitionInToVehicle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActivateDirectTransitionOutFromVehicle: 'BoolChannelData' in Casablanca, 'CharacterStatePublicBoolChannelData' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		ActivateDirectTransitionOutFromVehicleUnion ActivateDirectTransitionOutFromVehicle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrentEntryIndex: 'IntChannelData' in Casablanca, 'CharacterStatePublicIntChannelData' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		CurrentEntryIndexUnion CurrentEntryIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LastEntryIndex: 'IntChannelData' in Casablanca, 'CharacterStatePublicIntChannelData' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		LastEntryIndexUnion LastEntryIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleType: 'IntChannelData' in Casablanca, 'CharacterStatePublicIntChannelData' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		VehicleTypeUnion VehicleType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrentSeatType: 'IntChannelData' in Casablanca, 'CharacterStatePublicIntChannelData' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		CurrentSeatTypeUnion CurrentSeatType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LastSeatType: 'IntChannelData' in Casablanca, 'CharacterStatePublicIntChannelData' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		LastSeatTypeUnion LastSeatType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpecialMoves: 'IntChannelData' in Casablanca, 'CharacterStatePublicIntChannelData' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		SpecialMovesUnion SpecialMoves
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleEnterDirection: 'FloatChannelData' in Casablanca, 'CharacterStatePublicFloatChannelData' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		VehicleEnterDirectionUnion VehicleEnterDirection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleEnterDirectionRelativeVehicle: 'FloatChannelData' in Casablanca, 'CharacterStatePublicFloatChannelData' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		VehicleEnterDirectionRelativeVehicleUnion VehicleEnterDirectionRelativeVehicle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlignTransformRoot: 'TransformChannelData' in Casablanca, 'CharacterStatePublicTransformChannelData' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		AlignTransformRootUnion AlignTransformRoot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlignTransformCurrentEntry: 'TransformChannelData' in Casablanca, 'CharacterStatePublicTransformChannelData' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		AlignTransformCurrentEntryUnion AlignTransformCurrentEntry
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlignTransformLastEntry: 'TransformChannelData' in Casablanca, 'CharacterStatePublicTransformChannelData' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		AlignTransformLastEntryUnion AlignTransformLastEntry
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsInVehicle: 'BoolChannelData' in Casablanca, 'CharacterStatePublicBoolChannelData' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		IsInVehicleUnion IsInVehicle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InVehicleTransition: 'BoolChannelData' in Casablanca, 'CharacterStatePublicBoolChannelData' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		InVehicleTransitionUnion InVehicleTransition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InVehicleExitTransition: 'BoolChannelData' in Casablanca, 'CharacterStatePublicBoolChannelData' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		InVehicleExitTransitionUnion InVehicleExitTransition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableDrivingInputDuringTransition: 'BoolChannelData' in Casablanca, 'CharacterStatePublicBoolChannelData' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		EnableDrivingInputDuringTransitionUnion EnableDrivingInputDuringTransition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableFireInputDuringTransition: 'BoolChannelData' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IBoolChannelData? EnableFireInputDuringTransition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlignIndex: 'IntChannelData' in Casablanca, 'CharacterStatePublicIntChannelData' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		AlignIndexUnion AlignIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RotationWeight: 'FloatChannelData' in Casablanca, 'CharacterStatePublicFloatChannelData' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		RotationWeightUnion RotationWeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TranslationWeight: 'Vec3ChannelData' in Casablanca, 'CharacterStatePublicVec3ChannelData' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		TranslationWeightUnion TranslationWeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PhysicsTransform: 'TransformChannelData' in Casablanca, 'CharacterStatePublicTransformChannelData' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		PhysicsTransformUnion PhysicsTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConnectTransform: 'TransformChannelData' in Casablanca, 'CharacterStatePublicTransformChannelData' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		ConnectTransformUnion ConnectTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShouldKillPlayersIfVehicleDestroyed: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: true in Casablanca.<br/>
		/// </remarks>
		bool ShouldKillPlayersIfVehicleDestroyed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableFireInputDuringTransitionDriver: 'CharacterStatePublicBoolChannelData' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ICharacterStatePublicBoolChannelData? EnableFireInputDuringTransitionDriver
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsInOpenSeat: 'CharacterStatePublicBoolChannelData' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ICharacterStatePublicBoolChannelData? IsInOpenSeat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableFireInputDuringTransitionCommon: 'CharacterStatePublicBoolChannelData' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ICharacterStatePublicBoolChannelData? EnableFireInputDuringTransitionCommon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xe3de7a05: 'CharacterStatePublicBoolChannelData' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ICharacterStatePublicBoolChannelData? _field_0xe3de7a05
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleCategory: 'CharacterStatePublicIntChannelData' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ICharacterStatePublicIntChannelData? VehicleCategory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SetPhysicsShape: 'CharacterStatePublicIntChannelData' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ICharacterStatePublicIntChannelData? SetPhysicsShape
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableSeatSwitchDuringTransition: 'CharacterStatePublicBoolChannelData' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ICharacterStatePublicBoolChannelData? EnableSeatSwitchDuringTransition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TransitionInvisibleTime: 'Float32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0.1 in Kingston.<br/>
		/// </remarks>
		float TransitionInvisibleTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
