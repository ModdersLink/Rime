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
	/// CharGenPaperdollManagerEntityData, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface ICharGenPaperdollManagerEntityData :
		IEntityData
	{
		/// <remarks>
		/// SliderConfigurations: 'UIHeadMorphConfiguration[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<IUIHeadMorphConfiguration?> SliderConfigurations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraControl: 'CharGenPaperdollCameraControls' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { MaxAdditionalFov: 10.0, FOVInterpolationSpeed: 5.0, RotationSpeed: 2.0, FOVStep: 1.1 } in DAI.<br/>
		/// </remarks>
		ICharGenPaperdollCameraControls CameraControl
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GenderOverride: 'Int32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: -1 in DAI.<br/>
		/// </remarks>
		int GenderOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RaceOverride: 'Int32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: -1 in DAI.<br/>
		/// </remarks>
		int RaceOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UploadChargenDataTimeoutInSeconds: 'Float32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 30.0 in DAI.<br/>
		/// </remarks>
		float UploadChargenDataTimeoutInSeconds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NonEnglishToEnglishHashes: 'NonEnglishToEnglishHashes' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// Default: { HashArray: null } in DAI.<br/>
		/// </remarks>
		INonEnglishToEnglishHashes NonEnglishToEnglishHashes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
