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
	/// SPMissionManagerEntityData, declared in Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Walrus.<br/>
	/// </remarks>
	public interface ISPMissionManagerEntityData :
		IEntityData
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
		/// MissionsList: 'SPMissionsListInformationAsset' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		ISPMissionsListInformationAsset? MissionsList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MissionsListBundle: 'SPMissionsListInformationAssetBundle' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		ISPMissionsListInformationAssetBundle? MissionsListBundle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
