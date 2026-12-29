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
	/// AudioPatchData, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
	/// </remarks>
	public interface IAudioPatchData :
		IDataContainer
	{
		/// <summary>
		/// The type of AudioPatchData.EventObserversEntry, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAudioPatchDataResourceEntry: 'AudioPatchDataResourceEntry' from Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// IAudioResourceDataEntry: 'AudioResourceDataEntry' from Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		public union EventObserversEntryUnion(IAudioPatchDataResourceEntry, IAudioResourceDataEntry);

		/// <summary>
		/// The type of AudioPatchData.IsDeactivatedEntry, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAudioPatchDataResourceEntry: 'AudioPatchDataResourceEntry' from Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// IAudioResourceDataEntry: 'AudioResourceDataEntry' from Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		public union IsDeactivatedEntryUnion(IAudioPatchDataResourceEntry, IAudioResourceDataEntry);

		/// <summary>
		/// The type of AudioPatchData.StateEntry, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAudioPatchDataResourceEntry: 'AudioPatchDataResourceEntry' from Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// IAudioResourceDataEntry: 'AudioResourceDataEntry' from Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		public union StateEntryUnion(IAudioPatchDataResourceEntry, IAudioResourceDataEntry);

		/// <summary>
		/// The type of AudioPatchData.KernelEntry, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAudioPatchDataResourceEntry: 'AudioPatchDataResourceEntry' from Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// IAudioResourceDataEntry: 'AudioResourceDataEntry' from Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		public union KernelEntryUnion(IAudioPatchDataResourceEntry, IAudioResourceDataEntry);

		/// <summary>
		/// The type of AudioPatchData.IsDestructedEntry, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAudioPatchDataResourceEntry: 'AudioPatchDataResourceEntry' from Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// IAudioResourceDataEntry: 'AudioResourceDataEntry' from Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		public union IsDestructedEntryUnion(IAudioPatchDataResourceEntry, IAudioResourceDataEntry);

		/// <summary>
		/// The type of AudioPatchData.RequiredTraitEntries, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;I_type_0xba13b85d&gt;: '_type_0xba13b85d[]' from Dingo.<br/>
		/// IList&lt;I_type_0x0d565667&gt;: '_type_0x0d565667[]' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union RequiredTraitEntriesUnion(IList<I_type_0xba13b85d>, IList<I_type_0x0d565667>);

		/// <remarks>
		/// InputInterfaces: 'AudioPatchInterfaceEntryData[]' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: none in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		IList<IAudioPatchInterfaceEntryData> InputInterfaces
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReferenceFixupInfos: 'AudioResourceReferenceFixupInfo[]' in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// Flags: none in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// </remarks>
		IList<IAudioResourceReferenceFixupInfo> ReferenceFixupInfos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutputInterfaces: 'AudioPatchInterfaceEntryData[]' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: none in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		IList<IAudioPatchInterfaceEntryData> OutputInterfaces
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Resource: 'ResourceRef' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		ResourceRef Resource
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EntryPointOffsets: 'AudioPatchEntryPointOffsets' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Default: { Update: 0, Deactivate: 0, Destruct: 0, EntryPointRegister: 0, Construct: 0, Activate: 0 } in Beyond, Excalibur, FC25, FC26, Kingston, Madden25, Madden26, Talladega, { _field_0xe4a204e9: 0, _field_0x872e5d60: 0, _field_0x661c838c: 0, EntryPointRegister: 0, _field_0x99cd2bd3: 0, Update: 0 } in Dingo, { Destruct: 0, Activate: 0, EntryPointRegister: 0, Deactivate: 0, Construct: 0, Update: 0 } in Dingo_1.0.32.5, { EntryPointRegister: 0, Update: 0, Deactivate: 0, Activate: 0, Construct: 0, Destruct: 0 } in Glacier, { Destruct: 0, Update: 0, Deactivate: 0, Construct: 0, Activate: 0, EntryPointRegister: 0 } in Morrison.<br/>
		/// </remarks>
		IAudioPatchEntryPointOffsets EntryPointOffsets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugData: 'Sha1' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: "0000000000000000000000000000000000000000" in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		Sha1 DebugData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EventObserversEntry: 'AudioPatchDataResourceEntry' in Beyond, Excalibur, Kingston, Morrison, Talladega, 'AudioResourceDataEntry' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Default: { Offset: 0, Size: 0 } in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Kingston, Madden25, Madden26, Talladega, { Size: 0, Offset: 0 } in Glacier, Morrison.<br/>
		/// </remarks>
		EventObserversEntryUnion EventObserversEntry
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsDeactivatedEntry: 'AudioPatchDataResourceEntry' in Beyond, Excalibur, Kingston, Morrison, Talladega, 'AudioResourceDataEntry' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Default: { Offset: 0, Size: 0 } in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Kingston, Madden25, Madden26, Talladega, { Size: 0, Offset: 0 } in Glacier, Morrison.<br/>
		/// </remarks>
		IsDeactivatedEntryUnion IsDeactivatedEntry
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StateEntry: 'AudioPatchDataResourceEntry' in Beyond, Excalibur, Kingston, Morrison, Talladega, 'AudioResourceDataEntry' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Default: { Offset: 0, Size: 0 } in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Kingston, Madden25, Madden26, Talladega, { Size: 0, Offset: 0 } in Glacier, Morrison.<br/>
		/// </remarks>
		StateEntryUnion StateEntry
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutputInterfaceEntry: 'AudioPatchDataResourceEntry' in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// Flags: Blittable in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// Default: { Offset: 0, Size: 0 } in Beyond, Excalibur, Kingston, Talladega, { Size: 0, Offset: 0 } in Morrison.<br/>
		/// </remarks>
		IAudioPatchDataResourceEntry OutputInterfaceEntry
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KernelEntry: 'AudioPatchDataResourceEntry' in Beyond, Excalibur, Kingston, Morrison, Talladega, 'AudioResourceDataEntry' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Default: { Offset: 0, Size: 0 } in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Kingston, Madden25, Madden26, Talladega, { Size: 0, Offset: 0 } in Glacier, Morrison.<br/>
		/// </remarks>
		KernelEntryUnion KernelEntry
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsDestructedEntry: 'AudioPatchDataResourceEntry' in Beyond, Excalibur, Kingston, Morrison, Talladega, 'AudioResourceDataEntry' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Default: { Offset: 0, Size: 0 } in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Kingston, Madden25, Madden26, Talladega, { Size: 0, Offset: 0 } in Glacier, Morrison.<br/>
		/// </remarks>
		IsDestructedEntryUnion IsDestructedEntry
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutputInterfaceAlignment: 'UInt32' in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// Default: 0 in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// </remarks>
		uint OutputInterfaceAlignment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReferenceData: 'AudioResourceReferenceData' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Default: { ReferenceFixupInfos: null, ReferenceOffsets: null } in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26, { ReferenceOffsets: null, ReferenceFixupInfos: null } in Glacier.<br/>
		/// </remarks>
		IAudioResourceReferenceData ReferenceData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RequiredTraitEntries: '_type_0xba13b85d[]' in Dingo, '_type_0x0d565667[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		RequiredTraitEntriesUnion RequiredTraitEntries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xd1cf84fb: 'AudioPatchInterfaceEntryData[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<IAudioPatchInterfaceEntryData> _field_0xd1cf84fb
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xb4390e81: 'AudioPatchTypeOffsetPair[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<IAudioPatchTypeOffsetPair> _field_0xb4390e81
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x93ba2626: 'AudioPatchInterfaceEntryData[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<IAudioPatchInterfaceEntryData> _field_0x93ba2626
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TraitEntries: 'AudioPatchTraitEntry[]' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IList<IAudioPatchTraitEntry> TraitEntries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugGraphGuids: 'Guid[]' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IList<Guid> DebugGraphGuids
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x3604b058: 'AudioPatchTypeOffsetPair[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<IAudioPatchTypeOffsetPair> _field_0x3604b058
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xf7ff16bc: 'AudioPatchInterfaceAsset[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<IAudioPatchInterfaceAsset?> _field_0xf7ff16bc
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExpressionDebugData: 'Sha1' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: "0000000000000000000000000000000000000000" in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		Sha1 ExpressionDebugData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x7f8290fd: 'AudioResourceDataEntry' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Offset: 0, Size: 0 } in Dingo.<br/>
		/// </remarks>
		IAudioResourceDataEntry _field_0x7f8290fd
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xaecddc60: 'AudioResourceDataEntry' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Offset: 0, Size: 0 } in Dingo.<br/>
		/// </remarks>
		IAudioResourceDataEntry _field_0xaecddc60
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x8541242b: 'AudioResourceDataEntry' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Offset: 0, Size: 0 } in Dingo.<br/>
		/// </remarks>
		IAudioResourceDataEntry _field_0x8541242b
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xa9d70dfc: 'AudioResourceDataEntry' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Offset: 0, Size: 0 } in Dingo.<br/>
		/// </remarks>
		IAudioResourceDataEntry _field_0xa9d70dfc
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x045c1026: 'AudioResourceDataEntry' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Offset: 0, Size: 0 } in Dingo.<br/>
		/// </remarks>
		IAudioResourceDataEntry _field_0x045c1026
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xd9443acf: 'AudioResourceDataEntry' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Offset: 0, Size: 0 } in Dingo.<br/>
		/// </remarks>
		IAudioResourceDataEntry _field_0xd9443acf
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xa33684d7: 'UInt32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		uint _field_0xa33684d7
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xd150b885: 'UInt32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		uint _field_0xd150b885
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x4a52bb03: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x4a52bb03
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x55ef1ff6: 'AudioPatchInterfaceAsset[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IList<IAudioPatchInterfaceAsset?> _field_0x55ef1ff6
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KernelStateTypePatches: 'AudioPatchTypeOffsetPair[]' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IList<IAudioPatchTypeOffsetPair> KernelStateTypePatches
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VariableInfos: 'AudioPatchTypeOffsetPair[]' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IList<IAudioPatchTypeOffsetPair> VariableInfos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutputsEntry: 'AudioResourceDataEntry' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: { Offset: 0, Size: 0 } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IAudioResourceDataEntry OutputsEntry
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutputsOffset: 'UInt32' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: 0 in Dingo_1.0.32.5.<br/>
		/// </remarks>
		uint OutputsOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutputsAlignment: 'UInt32' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: 0 in Dingo_1.0.32.5.<br/>
		/// </remarks>
		uint OutputsAlignment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x53b0b685: 'Boolean' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: false in Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool _field_0x53b0b685
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutputInterfacesEntry: 'AudioResourceDataEntry' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Default: { Offset: 0, Size: 0 } in FC25, FC26, Madden25, Madden26, { Size: 0, Offset: 0 } in Glacier.<br/>
		/// </remarks>
		IAudioResourceDataEntry OutputInterfacesEntry
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutputInterfacesAlignment: 'UInt32' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		uint OutputInterfacesAlignment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AreOutputInterfacesBlittable: 'Boolean' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: false in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		bool AreOutputInterfacesBlittable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
