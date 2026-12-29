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
	/// StartCameraVariableBlendRequestCameraActionData, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IStartCameraVariableBlendRequestCameraActionData :
		ICameraActionData
	{
		/// <summary>
		/// The type of StartCameraVariableBlendRequestCameraActionData.BlendRequest, which differs between games.
		/// </summary>
		/// <remarks>
		/// ICameraVariableBlendingRequestBaseData?: 'CameraVariableBlendingRequestBaseData' from Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// ICameraVariableBlendingRequestData?: 'CameraVariableBlendingRequestData' from FC25, Madden25.<br/>
		/// </remarks>
		public union BlendRequestUnion(ICameraVariableBlendingRequestBaseData?, ICameraVariableBlendingRequestData?);

		/// <remarks>
		/// EaseInBlend: 'CameraBlendData' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		ICameraBlendData? EaseInBlend
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlendRequest: 'CameraVariableBlendingRequestBaseData' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, 'CameraVariableBlendingRequestData' in FC25, Madden25.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		BlendRequestUnion BlendRequest
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
