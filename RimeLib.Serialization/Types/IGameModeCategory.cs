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
	/// GameModeCategory, declared in Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Roboto.<br/>
	/// </remarks>
	public interface IGameModeCategory :
		IDataContainerPolicyAsset,
		IGameplayTag
	{
		/// <remarks>
		/// CategoryHash: 'UInt32' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: 0 in Genesis.<br/>
		/// </remarks>
		uint CategoryHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
