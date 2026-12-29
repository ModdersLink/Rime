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
	/// FixedPayloadProvider, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IFixedPayloadProvider :
		IPayloadProviderBase
	{
		/// <remarks>
		/// EncounterTableEntry: 'EncounterTableEntry' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { Column: "", ConditionalPayloads: null, Row: "", RowHash: 0, ColumnHash: 0 } in Morrison.<br/>
		/// </remarks>
		IEncounterTableEntry EncounterTableEntry
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Payload: 'Payload' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { PayloadEntries: null, PayloadDispenseSize: 1 } in Morrison.<br/>
		/// </remarks>
		IPayload Payload
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CreaturePalette: 'CreaturePalette' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		ICreaturePalette? CreaturePalette
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetValue: 'PayloadValue' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		PayloadValue TargetValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PortalBatches: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool PortalBatches
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
