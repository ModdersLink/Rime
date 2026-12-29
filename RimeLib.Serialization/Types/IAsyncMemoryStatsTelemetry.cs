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
	/// AsyncMemoryStatsTelemetry, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in NFS12.<br/>
	/// </remarks>
	public interface IAsyncMemoryStatsTelemetry
	{
		/// <remarks>
		/// MemoryTypeGrandTotals: 'AsyncMemoryTypeStatsTelemetry[]' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IList<IAsyncMemoryTypeStatsTelemetry> MemoryTypeGrandTotals
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Categories: 'AsyncMemoryCategoryStatsTelemetry[]' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IList<IAsyncMemoryCategoryStatsTelemetry> Categories
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
