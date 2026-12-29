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
	/// OpticksCameraDataListEntry, declared in FC26, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC26, Madden26.<br/>
	/// </remarks>
	public interface IOpticksCameraDataListEntry :
		IDataContainer
	{
		/// <remarks>
		/// GameCameraData: 'OpticksGameCameraData' in FC26, Madden26.<br/>
		/// Flags: none in FC26, Madden26.<br/>
		/// </remarks>
		IOpticksGameCameraData? GameCameraData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Key: 'CString' in FC26, Madden26.<br/>
		/// Flags: none in FC26, Madden26.<br/>
		/// Default: "" in FC26, Madden26.<br/>
		/// </remarks>
		string Key
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraType: 'OpticksCameraType' in FC26, Madden26.<br/>
		/// Flags: Blittable in FC26, Madden26.<br/>
		/// Default: 0 in FC26, Madden26.<br/>
		/// </remarks>
		OpticksCameraType CameraType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
