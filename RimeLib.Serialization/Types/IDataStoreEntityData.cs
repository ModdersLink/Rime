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
	/// DataStoreEntityData, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26, Talladega.<br/>
	/// </remarks>
	public interface IDataStoreEntityData :
		ISyncUpdateClientEntityData
	{
		/// <remarks>
		/// DataStoreItems: 'DataStoreItemDesc[]' in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		IList<IDataStoreItemDesc> DataStoreItems
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
