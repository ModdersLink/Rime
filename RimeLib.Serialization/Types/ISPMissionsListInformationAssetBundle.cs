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
	/// SPMissionsListInformationAssetBundle, declared in Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Walrus.<br/>
	/// </remarks>
	public interface ISPMissionsListInformationAssetBundle :
		IAsset
	{
		/// <remarks>
		/// SaveFileVersionNumber: 'Int32' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 0 in Walrus.<br/>
		/// </remarks>
		int SaveFileVersionNumber
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RegularMissionsList: 'SPMissionsListInformationAsset' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		ISPMissionsListInformationAsset? RegularMissionsList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TrialMissionsList: 'SPMissionsListInformationAsset' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		ISPMissionsListInformationAsset? TrialMissionsList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
