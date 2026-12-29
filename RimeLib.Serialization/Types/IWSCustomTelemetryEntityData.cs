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
	/// WSCustomTelemetryEntityData, declared in Incom, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Walrus.<br/>
	/// </remarks>
	public interface IWSCustomTelemetryEntityData :
		IEntityData
	{
		/// <remarks>
		/// Realm: 'Realm' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 2 in Incom, Walrus.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Params: 'TelemetryParameterDataProperty[]' in Incom, Walrus.<br/>
		/// Flags: none in Incom, Walrus.<br/>
		/// </remarks>
		IList<ITelemetryParameterDataProperty> Params
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Service: 'CString' in Incom, Walrus.<br/>
		/// Flags: LayoutImmutable in Incom, Walrus.<br/>
		/// Default: "" in Incom, Walrus.<br/>
		/// </remarks>
		string Service
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Action: 'CString' in Incom, Walrus.<br/>
		/// Flags: LayoutImmutable in Incom, Walrus.<br/>
		/// Default: "" in Incom, Walrus.<br/>
		/// </remarks>
		string Action
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
