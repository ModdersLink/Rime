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
	/// TelemetryPinEventEntityData, declared in Casablanca, Genesis, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Genesis, Tunguska.<br/>
	/// </remarks>
	public interface ITelemetryPinEventEntityData :
		IEntityData
	{
		/// <remarks>
		/// Realm: 'Realm' in Casablanca, Genesis, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Genesis, Tunguska.<br/>
		/// Default: 2 in Casablanca, Genesis, Tunguska.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EventName: 'CString' in Casablanca, Genesis, Tunguska.<br/>
		/// Flags: LayoutImmutable in Casablanca, Genesis, Tunguska.<br/>
		/// Default: "" in Casablanca, Genesis, Tunguska.<br/>
		/// </remarks>
		string EventName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Params: 'TelemetryParameterDataProperty[]' in Casablanca, Genesis, Tunguska.<br/>
		/// Flags: none in Casablanca, Genesis, Tunguska.<br/>
		/// </remarks>
		IList<ITelemetryParameterDataProperty> Params
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
