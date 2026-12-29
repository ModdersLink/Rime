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
	/// WSPersistenceCategories, declared in Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Walrus.<br/>
	/// </remarks>
	public interface IWSPersistenceCategories :
		IAsset
	{
		/// <remarks>
		/// Categories: 'WSPersistenceCategoryData[]' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IList<IWSPersistenceCategoryData> Categories
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
