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
	/// ExistenceRuleSetRule, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IExistenceRuleSetRule :
		IExistenceRule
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
		/// ExistenceRuleSet: 'ExistenceRuleSet' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IExistenceRuleSet? ExistenceRuleSet
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
