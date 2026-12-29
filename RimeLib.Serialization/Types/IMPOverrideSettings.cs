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
	/// MPOverrideSettings, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// Default of SystemSettings.Name: "MPOverrideSettings" in DAI.<br/>
	/// </remarks>
	public interface IMPOverrideSettings :
		ISystemSettings
	{
		/// <remarks>
		/// BakedOverridesAsset: 'MPOverrideTable' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IMPOverrideTable? BakedOverridesAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
