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
	/// DiceAIPositioningSystemSettings, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IDiceAIPositioningSystemSettings :
		IOwnedDataContainerPolicyAsset
	{
		/// <remarks>
		/// RequestQueueSettings: '_type_0xa9c534f2' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { DynamicPrioritySettings: { Factors: null, _field_0x83970fd0: 8 }, QueueMode: 0 } in Glacier.<br/>
		/// </remarks>
		I_type_0xa9c534f2 RequestQueueSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BookingLayerSettings: 'DiceAIPositioningBookingLayerSettings' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { LayerConfigS: null } in Glacier.<br/>
		/// </remarks>
		IDiceAIPositioningBookingLayerSettings BookingLayerSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreferredAreaSettings: 'DiceAIPositioningPreferredAreaSettings' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { _field_0x71cac43b: null } in Glacier.<br/>
		/// </remarks>
		IDiceAIPositioningPreferredAreaSettings PreferredAreaSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PathSettings: 'DiceAIPositioningPathSettings' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { QueryExecutionMode: 1, _field_0x32a06f97: 0.5, _field_0xb2981713: 100, _field_0x3f877576: 4, _field_0xf195847d: 0.0, _field_0x62135de0: 50.0, _field_0xdfdd8847: 0.75, _field_0x25fa8dcb: 200.0 } in Glacier.<br/>
		/// </remarks>
		IDiceAIPositioningPathSettings PathSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BatchScoringSettings: 'DiceAIPositioningBatchScoringSettings' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { UpdatePass: 4, _field_0xc8a31b90: 50, MaxBatchCount: 1, _field_0x7ec5985f: false } in Glacier.<br/>
		/// </remarks>
		IDiceAIPositioningBatchScoringSettings BatchScoringSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x8dd73ca8: 'UInt32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 800 in Glacier.<br/>
		/// </remarks>
		uint _field_0x8dd73ca8
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x041d7adf: 'UInt32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 800 in Glacier.<br/>
		/// </remarks>
		uint _field_0x041d7adf
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
