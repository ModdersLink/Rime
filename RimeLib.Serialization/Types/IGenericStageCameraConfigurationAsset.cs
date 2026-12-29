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
	/// GenericStageCameraConfigurationAsset, declared in Contact, DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI.<br/>
	/// </remarks>
	public interface IGenericStageCameraConfigurationAsset :
		IDataContainerPolicyAsset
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
		/// StageCameraCinebotModes: 'StageCameraCinebotMode[]' in Contact, DAI.<br/>
		/// Flags: none in Contact, DAI.<br/>
		/// </remarks>
		IList<IStageCameraCinebotMode?> StageCameraCinebotModes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
