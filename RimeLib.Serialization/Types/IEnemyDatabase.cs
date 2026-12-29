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
	/// EnemyDatabase, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IEnemyDatabase :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// EnemyType: 'EnemyType[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IEnemyType> EnemyType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
