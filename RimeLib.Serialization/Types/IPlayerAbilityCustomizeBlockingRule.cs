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
	/// PlayerAbilityCustomizeBlockingRule, declared in Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Kingston, Walrus.<br/>
	/// </remarks>
	public interface IPlayerAbilityCustomizeBlockingRule :
		IPlayerAbilityCustomizeBlockingRuleBase
	{
		/// <remarks>
		/// PlayerAbilityBlocked: 'UInt32[]' in Kingston, Walrus.<br/>
		/// Flags: none in Kingston, Walrus.<br/>
		/// </remarks>
		IList<uint> PlayerAbilityBlocked
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerAbilitySource: 'UInt32' in Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston, Walrus.<br/>
		/// Default: 0 in Kingston, Walrus.<br/>
		/// </remarks>
		uint PlayerAbilitySource
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
