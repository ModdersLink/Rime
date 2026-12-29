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
	/// GearSlotData, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IGearSlotData :
		IDataContainer
	{
		/// <remarks>
		/// DefaultAction: 'ActionIdentifier' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// Default: { Tags: { Tags: null }, ActionBundleGuid: "00000000-0000-0000-0000-000000000000", ActionIndex: -1, Alias: -1, IgnoreNoInputActions: false } in Beyond, { Tags: { Tags: null }, SourceEntity: 0, ActionBundleGuid: "00000000-0000-0000-0000-000000000000", Alias: { Hash: 0 }, ActionIndex: -1, IgnoreConcurrentActions: false, IgnoreNoInputActions: false } in Morrison.<br/>
		/// </remarks>
		IActionIdentifier DefaultAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Bundle: 'ActionBundleData' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IActionBundleData? Bundle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Bundle2: 'ActionBundleData' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IActionBundleData? Bundle2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Bundle3: 'ActionBundleData' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IActionBundleData? Bundle3
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Bundle4: 'ActionBundleData' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IActionBundleData? Bundle4
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProxyBank: 'AntRef' in Beyond, Morrison.<br/>
		/// Flags: Blittable in Beyond, none in Morrison.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Beyond, { AssetRef: null } in Morrison.<br/>
		/// </remarks>
		IAntRef ProxyBank
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShouldBundle4TriggerActiveState: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: true in Beyond.<br/>
		/// </remarks>
		bool ShouldBundle4TriggerActiveState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TryAllActions: 'Boolean' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: false in Beyond, Morrison.<br/>
		/// </remarks>
		bool TryAllActions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShouldBundle3TriggerActiveState: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: true in Beyond.<br/>
		/// </remarks>
		bool ShouldBundle3TriggerActiveState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShouldBundle2TriggerActiveState: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: true in Beyond.<br/>
		/// </remarks>
		bool ShouldBundle2TriggerActiveState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShouldBundle1TriggerActiveState: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: true in Beyond.<br/>
		/// </remarks>
		bool ShouldBundle1TriggerActiveState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Bundles: 'GearSlotBundleData[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IGearSlotBundleData> Bundles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
