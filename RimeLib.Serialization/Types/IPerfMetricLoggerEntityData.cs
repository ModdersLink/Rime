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
	/// PerfMetricLoggerEntityData, declared in PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW3.<br/>
	/// </remarks>
	public interface IPerfMetricLoggerEntityData :
		IEntityData
	{
		/// <remarks>
		/// Realm: 'Realm' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 0 in PVZGW3.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Metrics: 'PerfMetricGroupData[]' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IList<IPerfMetricGroupData> Metrics
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimerCategorySet: 'CString' in PVZGW3.<br/>
		/// Flags: LayoutImmutable in PVZGW3.<br/>
		/// Default: "" in PVZGW3.<br/>
		/// </remarks>
		string TimerCategorySet
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
