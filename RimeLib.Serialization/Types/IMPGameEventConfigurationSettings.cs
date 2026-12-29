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
	/// MPGameEventConfigurationSettings, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// Default of SystemSettings.Name: "MPGameEventConfigurationSettings" in DAI.<br/>
	/// </remarks>
	public interface IMPGameEventConfigurationSettings :
		ISystemSettings
	{
		/// <remarks>
		/// StatsRulesJSON: 'CString' in DAI.<br/>
		/// Flags: LayoutImmutable in DAI.<br/>
		/// Default: "" in DAI.<br/>
		/// </remarks>
		string StatsRulesJSON
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
