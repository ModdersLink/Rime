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
	/// WSSubViewData, declared in Incom, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IWSSubViewData :
		ISubViewData
	{
		/// <remarks>
		/// KillerHealthWaitTicks: 'Int32' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: -1 in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		int KillerHealthWaitTicks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowTeamSwitchFlag: 'CustomServerSetupFlag' in Whiteshark.<br/>
		/// Flags: none in Whiteshark.<br/>
		/// </remarks>
		ICustomServerSetupFlag? AllowTeamSwitchFlag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
