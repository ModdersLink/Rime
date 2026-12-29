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
	/// BWPartyMemberSettings, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// Default of SystemSettings.Name: "BWPartyMemberSettings" in DAI.<br/>
	/// </remarks>
	public interface IBWPartyMemberSettings :
		ISystemSettings
	{
		/// <remarks>
		/// Configuration: 'BWPartyMemberConfiguration' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IBWPartyMemberConfiguration? Configuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
