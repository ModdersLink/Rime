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
	/// StorytellerProxyBundle, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IStorytellerProxyBundle :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// RuntimeProxyList: 'StorytellerPrefabProxy[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IStorytellerPrefabProxy?> RuntimeProxyList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OptionalContentData: 'OptionalContentData[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IOptionalContentData> OptionalContentData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
