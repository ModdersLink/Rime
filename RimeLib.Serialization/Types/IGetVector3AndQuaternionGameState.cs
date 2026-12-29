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
	/// GetVector3AndQuaternionGameState, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IGetVector3AndQuaternionGameState :
		IGetAntGameStateData
	{
		/// <remarks>
		/// GameStateVec: 'AntRef' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// Default: { AssetRef: null } in Madden25, Madden26.<br/>
		/// </remarks>
		IAntRef GameStateVec
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameStateQuat: 'AntRef' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// Default: { AssetRef: null } in Madden25, Madden26.<br/>
		/// </remarks>
		IAntRef GameStateQuat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
