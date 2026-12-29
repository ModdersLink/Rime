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
	/// evaluation_settings, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface Ievaluation_settings :
		IAttribsysDataAsset
	{
		/// <remarks>
		/// acceptable_camera_score_thres: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26.<br/>
		/// </remarks>
		float acceptable_camera_score_thres
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
