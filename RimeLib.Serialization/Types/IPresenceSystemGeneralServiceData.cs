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
	/// PresenceSystemGeneralServiceData, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// </remarks>
	public interface IPresenceSystemGeneralServiceData :
		IPresenceServiceData
	{
		/// <remarks>
		/// DebugStoreData: 'FirstPartyStoreConfigurationData' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IFirstPartyStoreConfigurationData? DebugStoreData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
