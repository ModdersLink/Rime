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
	/// StageCameraEntityData, declared in Contact, DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI.<br/>
	/// </remarks>
	public interface IStageCameraEntityData :
		IStageObjectEntityData
	{
		/// <remarks>
		/// CinebotMode: 'StageCameraCinebotMode' in Contact, DAI.<br/>
		/// Flags: none in Contact, DAI.<br/>
		/// </remarks>
		IStageCameraCinebotMode? CinebotMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LookAt: 'StageMarkEntityData' in Contact, DAI.<br/>
		/// Flags: none in Contact, DAI.<br/>
		/// </remarks>
		IStageMarkEntityData? LookAt
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LookFrom: 'StageMarkEntityData' in Contact, DAI.<br/>
		/// Flags: none in Contact, DAI.<br/>
		/// </remarks>
		IStageMarkEntityData? LookFrom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FOV: 'Float32' in Contact, DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI.<br/>
		/// Default: 27.0 in Contact, DAI.<br/>
		/// </remarks>
		float FOV
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DofType: 'CameraDofType' in Contact, DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI.<br/>
		/// Default: 1 in Contact, DAI.<br/>
		/// </remarks>
		CameraDofType DofType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DofParameters: 'DofParameters' in Contact, DAI.<br/>
		/// Flags: none in Contact, DAI.<br/>
		/// Default: { FocusDistance: 2.0, Filter: 4, DofMaxBlur: 1.5, DofNearEnd: 2.0, DofNearStart: 1.0, DofFarStart: 1.0, DofFarEnd: 30.0, Aperture: null } in Contact, DAI.<br/>
		/// </remarks>
		IDofParameters DofParameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PoseSpecificCameras: 'PoseRestrictedStageCameraEntityData[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IPoseRestrictedStageCameraEntityData?> PoseSpecificCameras
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HdrParameters: 'HdrParameters' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { BloomScale: { x: 0.05, y: 0.05, z: 0.05 }, TonemapMethod: 2, MiddleGray: 0.25, MinExposure: 0.3, MaxExposure: 1.0, ExposureAdjustTime: 0.1 } in DAI.<br/>
		/// </remarks>
		IHdrParameters HdrParameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
