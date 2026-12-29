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
	/// ValidatePoseRigOpAsset, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IValidatePoseRigOpAsset :
		IRigOpAsset
	{
		/// <remarks>
		/// ValidationId: 'CString' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: "ValidatePose" in Glacier.<br/>
		/// </remarks>
		string ValidationId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ValidationJoints: 'JointMapTemplateIDAsset[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IJointMapTemplateIDAsset?> ValidationJoints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ValidateFullPose: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool ValidateFullPose
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
