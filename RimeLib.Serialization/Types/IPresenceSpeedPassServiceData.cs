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
	/// PresenceSpeedPassServiceData, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// </remarks>
	public interface IPresenceSpeedPassServiceData :
		IPresenceServiceData
	{
		/// <remarks>
		/// DebugPlayerRankConfig: 'PlayerRankConfigurationData' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IPlayerRankConfigurationData? DebugPlayerRankConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugSpeedPassConfig: 'SpeedPassConfigurationData' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		ISpeedPassConfigurationData? DebugSpeedPassConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
