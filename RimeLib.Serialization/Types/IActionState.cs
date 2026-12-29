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
	/// ActionState, declared in Beyond, Dingo, Dingo_1.0.32.5, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Glacier.<br/>
	/// </remarks>
	public interface IActionState :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// TerminationConditions: 'TerminationCondition[]' in Beyond, Glacier.<br/>
		/// Flags: none in Beyond, Glacier.<br/>
		/// </remarks>
		IList<ITerminationCondition?> TerminationConditions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ID: 'IDTag[]' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IList<IIDTag?> ID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RunActions: 'ActionFunctionEvent[]' in Beyond, Glacier.<br/>
		/// Flags: none in Beyond, Glacier.<br/>
		/// </remarks>
		IList<IActionFunctionEvent?> RunActions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartActions: 'GoapAction[]' in Beyond, Glacier.<br/>
		/// Flags: none in Beyond, Glacier.<br/>
		/// </remarks>
		IList<IGoapAction?> StartActions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InterruptActions: 'ActionFunctionEvent[]' in Beyond, Glacier.<br/>
		/// Flags: none in Beyond, Glacier.<br/>
		/// </remarks>
		IList<IActionFunctionEvent?> InterruptActions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FailActions: 'ActionFunctionEvent[]' in Beyond, Glacier.<br/>
		/// Flags: none in Beyond, Glacier.<br/>
		/// </remarks>
		IList<IActionFunctionEvent?> FailActions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SuccessActions: 'ActionFunctionEvent[]' in Beyond, Glacier.<br/>
		/// Flags: none in Beyond, Glacier.<br/>
		/// </remarks>
		IList<IActionFunctionEvent?> SuccessActions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EndActions: 'ActionFunctionEvent[]' in Beyond, Glacier.<br/>
		/// Flags: none in Beyond, Glacier.<br/>
		/// </remarks>
		IList<IActionFunctionEvent?> EndActions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Hash: 'UInt32' in Beyond, Glacier.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Blittable in Glacier.<br/>
		/// Default: 0 in Beyond, Glacier.<br/>
		/// </remarks>
		uint Hash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RequiredData: 'UInt32' in Beyond, Glacier.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Blittable in Glacier.<br/>
		/// Default: 0 in Beyond, Glacier.<br/>
		/// </remarks>
		uint RequiredData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Overrides: 'UInt32' in Beyond, Glacier.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Blittable in Glacier.<br/>
		/// Default: 0 in Beyond, Glacier.<br/>
		/// </remarks>
		uint Overrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Defaults: 'UInt32' in Beyond, Glacier.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Blittable in Glacier.<br/>
		/// Default: 0 in Beyond, Glacier.<br/>
		/// </remarks>
		uint Defaults
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Channels: 'UInt32' in Beyond, Glacier.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Blittable in Glacier.<br/>
		/// Default: 0 in Beyond, Glacier.<br/>
		/// </remarks>
		uint Channels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StackableChannels: 'Boolean' in Beyond, Glacier.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Blittable in Glacier.<br/>
		/// Default: false in Beyond, Glacier.<br/>
		/// </remarks>
		bool StackableChannels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IDTags: 'ActionStateIdTag[]' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IList<IActionStateIdTag?> IDTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Functions: 'ActionFunctionWrapper[]' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IList<IActionFunctionWrapper> Functions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EndEvents: 'ActionStateEndEvent[]' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IList<IActionStateEndEvent> EndEvents
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Id: 'IDTag[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IIDTag?> Id
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
