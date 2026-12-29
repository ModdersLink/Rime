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
	/// PlayerAbilityModifierUnlockModifier, declared in Casablanca, Glacier, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Kingston, Walrus.<br/>
	/// </remarks>
	public interface IPlayerAbilityModifierUnlockModifier :
		IPlayerAbilityModifier
	{
		/// <remarks>
		/// UnlockId: 'UInt32' in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: 0 in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// </remarks>
		uint UnlockId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinAbilityLevel: 'PlayerAbilityLevel' in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: 0 in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// </remarks>
		PlayerAbilityLevel MinAbilityLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxAbilityLevel: 'PlayerAbilityLevel' in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: 3 in Casablanca, Walrus, 4 in Glacier, Kingston.<br/>
		/// </remarks>
		PlayerAbilityLevel MaxAbilityLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
