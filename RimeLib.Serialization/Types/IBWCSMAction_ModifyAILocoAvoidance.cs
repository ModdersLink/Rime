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
	/// BWCSMAction_ModifyAILocoAvoidance, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// Default of BWCSMAction.ExecutionRealm: 1 in Morrison.<br/>
	/// </remarks>
	public interface IBWCSMAction_ModifyAILocoAvoidance :
		IBWCSMAction
	{
		/// <remarks>
		/// AvoidanceRadius: 'FloatProvider' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IFloatProvider? AvoidanceRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Entity: 'EntityProvider' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IEntityProvider? Entity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideAvoidanceGroupsThatBlock: 'ModifyAILocoRepulsorOperation' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		ModifyAILocoRepulsorOperation OverrideAvoidanceGroupsThatBlock
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AvoidanceGroupsToAvoid: 'UInt32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		uint AvoidanceGroupsToAvoid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AvoidanceGroupsThatBlock: 'UInt32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		uint AvoidanceGroupsThatBlock
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideAvoidanceGroupsToAvoid: 'ModifyAILocoRepulsorOperation' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		ModifyAILocoRepulsorOperation OverrideAvoidanceGroupsToAvoid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideAvoidanceRadius: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool OverrideAvoidanceRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResetAtTimeOff: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: true in Morrison.<br/>
		/// </remarks>
		bool ResetAtTimeOff
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
