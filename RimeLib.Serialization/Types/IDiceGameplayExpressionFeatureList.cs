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
	/// DiceGameplayExpressionFeatureList, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IDiceGameplayExpressionFeatureList :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// StatefulSimulationExpressions: 'SimulationExpressionGraph[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<ISimulationExpressionGraph?> StatefulSimulationExpressions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StatefulPresentationExpressions: 'PresentationExpressionGraph[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IPresentationExpressionGraph?> StatefulPresentationExpressions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SubSystemsUsedInFeatureList: 'DiceExpressionSubSystem[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<DiceExpressionSubSystem> SubSystemsUsedInFeatureList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x73fba69d: 'SimulationExpressionGraph[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<ISimulationExpressionGraph?> _field_0x73fba69d
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x9e7e6ffd: 'UInt32[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<uint> _field_0x9e7e6ffd
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MemoryInfo: 'DiceGameplayExpressionFeatureMemoryInfo' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { _field_0xd77c8142: 0, SyncedBufferSize: 0, TemporaryBufferSize: 0, ServerSyncedBufferSize: 0, _field_0x8adbbe03: 0 } in Glacier.<br/>
		/// </remarks>
		IDiceGameplayExpressionFeatureMemoryInfo MemoryInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xa0cff5d5: 'Significance' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		Significance _field_0xa0cff5d5
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
