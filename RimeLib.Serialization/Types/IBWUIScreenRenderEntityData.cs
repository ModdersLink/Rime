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
	/// BWUIScreenRenderEntityData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IBWUIScreenRenderEntityData :
		IRimeScreenRenderEntityData
	{
		/// <remarks>
		/// TelemetryScreenData: 'TelemetryUIScreenData' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { TelemetryScreenId: "", ExplicitScreenType: "", TelemetryScreenType: 0, IsGameScreen: false, SendTelemetry: true } in Morrison.<br/>
		/// </remarks>
		ITelemetryUIScreenData TelemetryScreenData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
