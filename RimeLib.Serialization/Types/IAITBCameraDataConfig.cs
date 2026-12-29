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
	/// AITBCameraDataConfig, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC25, FC26.<br/>
	/// </remarks>
	public interface IAITBCameraDataConfig
	{
		/// <summary>
		/// The type of AITBCameraDataConfig.GameplayCameras, which differs between games.
		/// </summary>
		/// <remarks>
		/// ICCCameraCollectionData?: 'CCCameraCollectionData' from FC25.<br/>
		/// IList&lt;ICCCameraCollectionData?&gt;: 'CCCameraCollectionData[]' from FC26.<br/>
		/// </remarks>
		public union GameplayCamerasUnion(ICCCameraCollectionData?, IList<ICCCameraCollectionData?>);

		/// <remarks>
		/// GameplayCameras: 'CCCameraCollectionData' in FC25, 'CCCameraCollectionData[]' in FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		GameplayCamerasUnion GameplayCameras
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsValid: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC26.<br/>
		/// </remarks>
		bool IsValid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
