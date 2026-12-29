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
	/// BWUIPageViewEntityData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IBWUIPageViewEntityData :
		IEntityData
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

		/// <remarks>
		/// ParentWidget: 'RimeWidgetBlueprint' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IRimeWidgetBlueprint? ParentWidget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoSendEvent: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: true in Morrison.<br/>
		/// </remarks>
		bool AutoSendEvent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
