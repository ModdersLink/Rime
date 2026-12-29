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
	/// ExpireQuestInfoComponentData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IExpireQuestInfoComponentData :
		IQuestInfoComponentData
	{
		/// <remarks>
		/// PersistenceUpdatesOnExpiration: 'ExpireQuestPersistenceSettings[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IExpireQuestPersistenceSettings?> PersistenceUpdatesOnExpiration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StaticAliasesToUpdateOnExpiration: 'ExpireQuestStaticAliasSettings[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IExpireQuestStaticAliasSettings?> StaticAliasesToUpdateOnExpiration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
