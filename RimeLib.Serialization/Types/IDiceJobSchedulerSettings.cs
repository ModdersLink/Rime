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
	/// DiceJobSchedulerSettings, declared in Casablanca, Glacier, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
	/// </remarks>
	public interface IDiceJobSchedulerSettings :
		ISystemSettings
	{
		/// <remarks>
		/// ConfigFileName: 'CString' in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: LayoutImmutable in Casablanca, Incom, Kingston, Walrus, none in Glacier.<br/>
		/// Default: "JobAffinities.yaml" in Casablanca, Glacier, Kingston, Walrus, "JobAffinitiesFourTwo.yaml" in Incom.<br/>
		/// </remarks>
		string ConfigFileName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
