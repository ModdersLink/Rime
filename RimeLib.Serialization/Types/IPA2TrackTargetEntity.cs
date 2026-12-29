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
	/// PA2TrackTargetEntity, declared in Beyond, FC25, FC26, Glacier, Morrison, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, FC25, FC26, Glacier, Morrison, Talladega.<br/>
	/// </remarks>
	public interface IPA2TrackTargetEntity :
		IPA2TrackTarget
	{
		/// <remarks>
		/// EntityTrack: 'EntityTrackBaseData' in Beyond, FC25, FC26, Glacier, Morrison, Talladega.<br/>
		/// Flags: none in Beyond, FC25, FC26, Glacier, Morrison, Talladega.<br/>
		/// </remarks>
		IEntityTrackBaseData? EntityTrack
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
