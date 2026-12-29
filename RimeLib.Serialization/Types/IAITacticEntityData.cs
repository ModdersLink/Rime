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
	/// AITacticEntityData, declared in Casablanca, Incom, NFS12, Tunguska, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Incom, NFS12, Tunguska, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IAITacticEntityData :
		IAIParameterEntityData,
		IEntityData
	{
		/// <summary>
		/// The type of AITacticEntityData.Tactic, which differs between games.
		/// </summary>
		/// <remarks>
		/// TacticsEnumeration: 'TacticsEnumeration' from Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// ITacticAsset?: 'TacticAsset' from NFS12.<br/>
		/// </remarks>
		public union TacticUnion(TacticsEnumeration, ITacticAsset?);

		/// <remarks>
		/// Tactic: 'TacticsEnumeration' in Casablanca, Incom, Tunguska, Walrus, Whiteshark, 'TacticAsset' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus, Whiteshark, none in NFS12.<br/>
		/// Default: 0 in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		TacticUnion Tactic
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoEnable: 'Boolean' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: false in NFS12.<br/>
		/// </remarks>
		bool AutoEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
