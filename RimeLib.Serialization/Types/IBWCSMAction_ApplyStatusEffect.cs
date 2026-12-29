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
	/// BWCSMAction_ApplyStatusEffect, declared in Beyond, DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, DAI.<br/>
	/// </remarks>
	public interface IBWCSMAction_ApplyStatusEffect :
		IBWCSMAction_TargetedBase,
		IBWCSMAction
	{
		/// <summary>
		/// The type of BWCSMAction_ApplyStatusEffect.StatusEffect, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBWStatusEffect?: 'BWStatusEffect' from Beyond.<br/>
		/// IStatusEffect?: 'StatusEffect' from DAI.<br/>
		/// </remarks>
		public union StatusEffectUnion(IBWStatusEffect?, IStatusEffect?);

		/// <remarks>
		/// CasterEntity: 'EntityProvider' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IEntityProvider? CasterEntity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StatusEffect: 'BWStatusEffect' in Beyond, 'StatusEffect' in DAI.<br/>
		/// Flags: none in Beyond, DAI.<br/>
		/// </remarks>
		StatusEffectUnion StatusEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RemoveAllStatusEffectOfSameType: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: true in Beyond.<br/>
		/// </remarks>
		bool RemoveAllStatusEffectOfSameType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ApplyStatusEffectOnExit: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool ApplyStatusEffectOnExit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RemoveWhenDone: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool RemoveWhenDone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
