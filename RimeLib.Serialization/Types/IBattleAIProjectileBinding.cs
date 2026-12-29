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
	/// BattleAIProjectileBinding, declared in Casablanca, Incom, Tunguska, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Casablanca, Incom, Walrus, ValueType in Tunguska, Whiteshark.<br/>
	/// </remarks>
	public interface IBattleAIProjectileBinding
	{
		/// <remarks>
		/// ProjectileFiringState: 'AntRef' in Casablanca.<br/>
		/// Flags: Blittable in Casablanca.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca.<br/>
		/// </remarks>
		IAntRef ProjectileFiringState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FireProjectile: 'AntRef' in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IAntRef FireProjectile
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
