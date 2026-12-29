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
	/// SetAnimatableIdGameState, declared in Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface ISetAnimatableIdGameState :
		ISetAntGameStateData
	{
		/// <remarks>
		/// GameState: 'AntRef' in Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Madden25, Madden26, Morrison.<br/>
		/// Default: { AssetRef: null } in Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IAntRef GameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Value: 'Int32' in Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Morrison, Blittable in Madden26.<br/>
		/// Default: -1 in Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		int Value
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
