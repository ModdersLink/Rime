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
	/// MultiSlotInputMapping, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Beyond, ValueType in Morrison.<br/>
	/// </remarks>
	public interface IMultiSlotInputMapping
	{
		/// <remarks>
		/// InputBinding: 'GearInputBinding' in Beyond, Morrison.<br/>
		/// Flags: Blittable in Beyond, none in Morrison.<br/>
		/// Default: { ProxyBankPointer: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, InputAction4: 899534898, InputAction: 899534898, InputAction2: 899534898, InputAction3: 899534898 } in Beyond, { ProxyBankPointer: { AssetRef: null }, InputActions: null } in Morrison.<br/>
		/// </remarks>
		IGearInputBinding InputBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Input: 'ActiveMultiSlotInput' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: 0 in Beyond, Morrison.<br/>
		/// </remarks>
		ActiveMultiSlotInput Input
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultActiveSlot: 'ItemAttachSlot' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: -1 in Beyond, Morrison.<br/>
		/// </remarks>
		ItemAttachSlot DefaultActiveSlot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
