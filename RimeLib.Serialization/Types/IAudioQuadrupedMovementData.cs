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
	/// AudioQuadrupedMovementData, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IAudioQuadrupedMovementData :
		IAudioMovementData
	{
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
		/// BodyFall: 'SoundAsset' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		ISoundAsset? BodyFall
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Movement: 'SoundAsset' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		ISoundAsset? Movement
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FrontLeftFoot: 'SoundAsset' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		ISoundAsset? FrontLeftFoot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FrontRightFoot: 'SoundAsset' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		ISoundAsset? FrontRightFoot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RearLeftFoot: 'SoundAsset' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		ISoundAsset? RearLeftFoot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RearRightFoot: 'SoundAsset' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		ISoundAsset? RearRightFoot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FrontLeftFootData: 'AudioMovementTrackedBoneData' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IAudioMovementTrackedBoneData? FrontLeftFootData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FrontRightFootData: 'AudioMovementTrackedBoneData' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IAudioMovementTrackedBoneData? FrontRightFootData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RearLeftFootData: 'AudioMovementTrackedBoneData' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IAudioMovementTrackedBoneData? RearLeftFootData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RearRightFootData: 'AudioMovementTrackedBoneData' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IAudioMovementTrackedBoneData? RearRightFootData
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
	}
}
