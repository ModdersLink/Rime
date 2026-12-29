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
	/// AudioHumanoidMovementData, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IAudioHumanoidMovementData :
		IAudioMovementData
	{
		/// <remarks>
		/// Equipment: 'SlotSound[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<ISlotSound?> Equipment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VelocityTolerance: 'Float32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0.0 in DAI.<br/>
		/// </remarks>
		float VelocityTolerance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BodyFall: 'SoundAsset' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		ISoundAsset? BodyFall
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HandMovement: 'SoundAsset' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		ISoundAsset? HandMovement
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LeftHand: 'AudioMovementTrackedBoneData' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IAudioMovementTrackedBoneData? LeftHand
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RightHand: 'AudioMovementTrackedBoneData' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IAudioMovementTrackedBoneData? RightHand
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Footsteps: 'SoundAsset' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		ISoundAsset? Footsteps
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LeftFoot: 'AudioMovementTrackedBoneData' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IAudioMovementTrackedBoneData? LeftFoot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RightFoot: 'AudioMovementTrackedBoneData' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IAudioMovementTrackedBoneData? RightFoot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FootPlantingPointerAsset: 'AntRef' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in DAI.<br/>
		/// </remarks>
		IAntRef FootPlantingPointerAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TraversalEnum: 'AntRef' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in DAI.<br/>
		/// </remarks>
		IAntRef TraversalEnum
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GroundPitchAsset: 'AntRef' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in DAI.<br/>
		/// </remarks>
		IAntRef GroundPitchAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GroundRollAsset: 'AntRef' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in DAI.<br/>
		/// </remarks>
		IAntRef GroundRollAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
