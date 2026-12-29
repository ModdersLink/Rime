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
	/// HostedModeInfo, declared in PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IHostedModeInfo
	{
		/// <remarks>
		/// HostedMode: 'CString' in PVZGW2, PVZGW3.<br/>
		/// Flags: LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: "" in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		string HostedMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RichPresence: 'OnlineRichPresenceString' in PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IOnlineRichPresenceString? RichPresence
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
