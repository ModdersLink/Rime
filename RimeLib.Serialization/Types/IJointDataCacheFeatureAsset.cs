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
	/// JointDataCacheFeatureAsset, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IJointDataCacheFeatureAsset :
		IAnimatableFeatureAsset
	{
		/// <remarks>
		/// JointIDs: 'JointMapTemplateIDAsset[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<IJointMapTemplateIDAsset?> JointIDs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameStateInfoList: 'JointDataCacheGameStateInfo[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<IJointDataCacheGameStateInfo?> GameStateInfoList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
