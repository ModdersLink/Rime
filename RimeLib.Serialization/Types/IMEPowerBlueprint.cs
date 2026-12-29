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
	/// MEPowerBlueprint, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IMEPowerBlueprint :
		IBlueprint
	{
		/// <remarks>
		/// EntryState: 'CSMStateReference' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		ICSMStateReference? EntryState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PowerConditions: 'PowerCondition[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IPowerCondition> PowerConditions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeferredPowerConditions: 'PowerCondition[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IPowerCondition> DeferredPowerConditions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeferredConditionalStatusEffect: 'MEStatusEffectReference' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { StatusEffect: null } in Contact.<br/>
		/// </remarks>
		IMEStatusEffectReference DeferredConditionalStatusEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnFailTimelineStatusEffect: 'MEStatusEffect' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IMEStatusEffect? OnFailTimelineStatusEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisplayPowerCells: 'BoolProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IBoolProvider? DisplayPowerCells
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IconState: 'IntegerProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IIntegerProvider? IconState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
