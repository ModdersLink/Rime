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
	/// SocialPlatformDataList, declared in FC25, FC26, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Madden26.<br/>
	/// </remarks>
	public interface ISocialPlatformDataList :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// SocialItems: 'SocialPlatformData[]' in FC25, FC26, Madden26.<br/>
		/// Flags: none in FC25, FC26, Madden26.<br/>
		/// </remarks>
		IList<ISocialPlatformData?> SocialItems
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
