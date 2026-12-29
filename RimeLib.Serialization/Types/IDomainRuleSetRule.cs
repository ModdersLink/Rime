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
	/// DomainRuleSetRule, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IDomainRuleSetRule :
		IDomainRule
	{
		/// <remarks>
		/// SuccessType: 'SuccessType' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0 in Contact.<br/>
		/// </remarks>
		SuccessType SuccessType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DomainRuleSet: 'DomainRuleSet' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IDomainRuleSet? DomainRuleSet
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
