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
	/// MetaMorphMeshResultDeltaPositions, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IMetaMorphMeshResultDeltaPositions :
		IDataContainer
	{
		/// <remarks>
		/// AdditiveDeltas: 'MetaMorphLodDeltaPositions' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// Default: { LodDeltas: null } in Madden25, Madden26.<br/>
		/// </remarks>
		IMetaMorphLodDeltaPositions AdditiveDeltas
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
