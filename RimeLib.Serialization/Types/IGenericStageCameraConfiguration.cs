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
	/// GenericStageCameraConfiguration, declared in Contact, DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI.<br/>
	/// Default of SystemSettings.Name: "StageCameraConfig" in Contact.<br/>
	/// </remarks>
	public interface IGenericStageCameraConfiguration :
		ISystemSettings
	{
		/// <remarks>
		/// DefaultStageCameraMode: 'StageCameraCinebotMode' in Contact, DAI.<br/>
		/// Flags: none in Contact, DAI.<br/>
		/// </remarks>
		IStageCameraCinebotMode? DefaultStageCameraMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultInstantWhiteboxCamera: 'StageCameraEntityData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IStageCameraEntityData? DefaultInstantWhiteboxCamera
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
