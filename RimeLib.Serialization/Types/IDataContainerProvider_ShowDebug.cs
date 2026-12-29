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
	/// DataContainerProvider_ShowDebug, declared in Beyond, Glacier, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Glacier, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IDataContainerProvider_ShowDebug :
		IDataContainerProvider
	{
		/// <remarks>
		/// Options: 'DataProviderDebugOptions' in Beyond, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Beyond, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Default: { AssertCondition: null, Who: null, DebugName: "ProviderDebug", ScreenPosition: { x: 100.0, y: 100.0 }, InstanceIndex: 0, Realm: 2, Log: false } in Beyond, { Who: null, AssertCondition: null, DebugName: "ProviderDebug", ScreenPosition: { X: 100.0, Y: 100.0 }, Realm: 2, InstanceIndex: -1, Log: false } in Glacier, { DebugName: "ProviderDebug", AssertCondition: null, Who: null, ScreenPosition: { x: 100.0, y: 100.0 }, Realm: 2, InstanceIndex: -1, Log: false } in Morrison.<br/>
		/// </remarks>
		IDataProviderDebugOptions Options
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Param: 'DataContainerProvider' in Beyond, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Beyond, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IDataContainerProvider? Param
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
