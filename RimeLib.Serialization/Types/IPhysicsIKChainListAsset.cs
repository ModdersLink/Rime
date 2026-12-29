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
	/// PhysicsIKChainListAsset, declared in FC25, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, Morrison.<br/>
	/// </remarks>
	public interface IPhysicsIKChainListAsset :
		IAntAsset
	{
		/// <remarks>
		/// Chains: 'PhysicsIKChainAsset[]' in FC25, Morrison.<br/>
		/// Flags: none in FC25, Morrison.<br/>
		/// </remarks>
		IList<IPhysicsIKChainAsset?> Chains
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
