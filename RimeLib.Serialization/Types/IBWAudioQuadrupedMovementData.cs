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
	/// BWAudioQuadrupedMovementData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IBWAudioQuadrupedMovementData :
		IBWAudioMovementData
	{
		/// <remarks>
		/// FootPlantingPointerAsset: 'AntRef' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact.<br/>
		/// </remarks>
		IAntRef FootPlantingPointerAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BodyFall: 'SoundAsset' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		ISoundAsset? BodyFall
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Movement: 'SoundAsset' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		ISoundAsset? Movement
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FrontLeftFoot: 'SoundAsset' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		ISoundAsset? FrontLeftFoot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FrontRightFoot: 'SoundAsset' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		ISoundAsset? FrontRightFoot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RearLeftFoot: 'SoundAsset' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		ISoundAsset? RearLeftFoot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RearRightFoot: 'SoundAsset' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		ISoundAsset? RearRightFoot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FrontLeftFootData: 'BWAudioMovementTrackedBoneData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IBWAudioMovementTrackedBoneData? FrontLeftFootData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FrontRightFootData: 'BWAudioMovementTrackedBoneData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IBWAudioMovementTrackedBoneData? FrontRightFootData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RearLeftFootData: 'BWAudioMovementTrackedBoneData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IBWAudioMovementTrackedBoneData? RearLeftFootData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RearRightFootData: 'BWAudioMovementTrackedBoneData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IBWAudioMovementTrackedBoneData? RearRightFootData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VelocityTolerance: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0.0 in Contact.<br/>
		/// </remarks>
		float VelocityTolerance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
