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
	/// AsyncMemorySubCategoryStatsTelemetry, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in NFS12.<br/>
	/// </remarks>
	public interface IAsyncMemorySubCategoryStatsTelemetry
	{
		/// <remarks>
		/// Name: 'CString' in NFS12.<br/>
		/// Flags: LayoutImmutable in NFS12.<br/>
		/// Default: "" in NFS12.<br/>
		/// </remarks>
		string Name
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MemoryTypeStats: 'AsyncMemoryTypeStatsTelemetry[]' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IList<IAsyncMemoryTypeStatsTelemetry> MemoryTypeStats
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
