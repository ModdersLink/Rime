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
	/// CreatureProfileCollection, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface ICreatureProfileCollection :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// Profiles: 'CreatureProfile[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<ICreatureProfile?> Profiles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
