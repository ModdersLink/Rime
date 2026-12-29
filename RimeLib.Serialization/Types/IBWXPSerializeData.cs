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
	/// BWXPSerializeData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IBWXPSerializeData :
		IDataContainer
	{
		/// <remarks>
		/// XP: 'BWProgressionTelemetryInfo' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { XPBucketName: "", XPBalance: 0, BucketId: 0, XPChange: 0, Category: 0, IsDebug: false } in Morrison.<br/>
		/// </remarks>
		IBWProgressionTelemetryInfo XP
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
