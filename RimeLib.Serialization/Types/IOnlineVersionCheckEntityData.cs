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
	/// OnlineVersionCheckEntityData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IOnlineVersionCheckEntityData :
		IEntityData
	{
		/// <remarks>
		/// DataVersionAsset: 'OnlineVersionData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IOnlineVersionData? DataVersionAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SettingVersionName: 'CString' in Contact.<br/>
		/// Flags: LayoutImmutable in Contact.<br/>
		/// Default: "" in Contact.<br/>
		/// </remarks>
		string SettingVersionName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
