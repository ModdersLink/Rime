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
	/// TelemetryTransaction, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// </remarks>
	public interface ITelemetryTransaction :
		IDataContainer
	{
		/// <remarks>
		/// Common: 'CommonData' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { SessionId: "", TransactionType: "" } in NFS12.<br/>
		/// </remarks>
		ICommonData Common
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
