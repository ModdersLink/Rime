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
	/// PA2TrackData, declared in Beyond, FC25, FC26, Glacier, Morrison, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, FC25, FC26, Glacier, Morrison, Talladega.<br/>
	/// </remarks>
	public interface IPA2TrackData :
		ILinkTrackData
	{
		/// <remarks>
		/// Keyframes: 'PA2TrackKeyframe[]' in Beyond, FC25, FC26, Glacier, Morrison, Talladega.<br/>
		/// Flags: none in Beyond, FC25, FC26, Glacier, Morrison, Talladega.<br/>
		/// </remarks>
		IList<IPA2TrackKeyframe?> Keyframes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PA2TargetPinNameId: 'Int32' in Beyond, FC25, FC26, Glacier, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Morrison, Talladega, Blittable in FC26, Glacier.<br/>
		/// Default: 0 in Beyond, FC25, FC26, Glacier, Morrison, Talladega.<br/>
		/// </remarks>
		int PA2TargetPinNameId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
