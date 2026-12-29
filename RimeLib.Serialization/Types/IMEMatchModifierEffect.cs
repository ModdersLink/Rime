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
	/// MEMatchModifierEffect, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IMEMatchModifierEffect :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// Description: 'LocalizedStringReference' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { StringId: 0 } in Contact.<br/>
		/// </remarks>
		ILocalizedStringReference Description
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerStatusEffect: 'MEStatusEffect' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IMEStatusEffect? PlayerStatusEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnemyStatusEffect: 'MEStatusEffect' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IMEStatusEffect? EnemyStatusEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
