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
	/// LicensedGolferBioInfo, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// </remarks>
	public interface ILicensedGolferBioInfo :
		IAsset
	{
		/// <remarks>
		/// BioInfo: 'OfflineGolferBioInfo' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// Default: { FirstName: "", Country: "", Portrait: "", LastName: "", Hometown: "", Nickname: 0, Gender: -1, HeightCentimeters: 191.77, Age: 0, CommentaryPronoun: -1 } in Talladega.<br/>
		/// </remarks>
		IOfflineGolferBioInfo BioInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
