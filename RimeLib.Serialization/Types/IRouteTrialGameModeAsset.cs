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
	/// RouteTrialGameModeAsset, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// </remarks>
	public interface IRouteTrialGameModeAsset :
		ICheckpointGameModeAsset
	{
		/// <remarks>
		/// RouteTrials: 'RouteTrialList' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// Default: { Trials: null } in Excalibur.<br/>
		/// </remarks>
		IRouteTrialList RouteTrials
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ModeDescription: 'CString' in Excalibur.<br/>
		/// Flags: LayoutImmutable in Excalibur.<br/>
		/// Default: "" in Excalibur.<br/>
		/// </remarks>
		string ModeDescription
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
