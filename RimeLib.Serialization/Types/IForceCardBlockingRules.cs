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
	/// ForceCardBlockingRules, declared in Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Whiteshark.<br/>
	/// </remarks>
	public interface IForceCardBlockingRules
	{
		/// <remarks>
		/// TypeRules: 'ForceCardTypeBlockingRule[]' in Whiteshark.<br/>
		/// Flags: none in Whiteshark.<br/>
		/// </remarks>
		IList<IForceCardTypeBlockingRule> TypeRules
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CardRules: 'ForceCardBlockingRule[]' in Whiteshark.<br/>
		/// Flags: none in Whiteshark.<br/>
		/// </remarks>
		IList<IForceCardBlockingRule> CardRules
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ListRules: 'ForceCardListBlockingRule[]' in Whiteshark.<br/>
		/// Flags: none in Whiteshark.<br/>
		/// </remarks>
		IList<IForceCardListBlockingRule> ListRules
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExternalRule: 'ForceCardExternalBlockingRule' in Whiteshark.<br/>
		/// Flags: none in Whiteshark.<br/>
		/// Default: { Types: null } in Whiteshark.<br/>
		/// </remarks>
		IForceCardExternalBlockingRule ExternalRule
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
