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
	/// MetricsContainerAsset, declared in Dingo, Dingo_1.0.32.5, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, PVZGW3.<br/>
	/// </remarks>
	public interface IMetricsContainerAsset :
		IAsset
	{
		/// <summary>
		/// The type of MetricsContainerAsset.ResourceNameHash, which differs between games.
		/// </summary>
		/// <remarks>
		/// ulong: 'UInt64' from Dingo, Dingo_1.0.32.5.<br/>
		/// uint: 'UInt32' from PVZGW3.<br/>
		/// </remarks>
		public union ResourceNameHashUnion(ulong, uint);

		/// <remarks>
		/// ContainerName: 'CString' in Dingo, Dingo_1.0.32.5, PVZGW3.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, LayoutImmutable in PVZGW3.<br/>
		/// Default: "" in Dingo, Dingo_1.0.32.5, PVZGW3.<br/>
		/// </remarks>
		string ContainerName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResourceNameHash: 'UInt64' in Dingo, Dingo_1.0.32.5, 'UInt32' in PVZGW3.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, PVZGW3.<br/>
		/// </remarks>
		ResourceNameHashUnion ResourceNameHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Budgets: 'MetricsBudgetItem[]' in Dingo, Dingo_1.0.32.5, PVZGW3.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, PVZGW3.<br/>
		/// </remarks>
		IList<IMetricsBudgetItem?> Budgets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChunkId: 'Guid' in Dingo, Dingo_1.0.32.5, PVZGW3.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Dingo, Dingo_1.0.32.5, PVZGW3.<br/>
		/// </remarks>
		Guid ChunkId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
