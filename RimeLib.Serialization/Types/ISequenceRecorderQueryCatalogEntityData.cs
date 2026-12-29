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
	/// SequenceRecorderQueryCatalogEntityData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface ISequenceRecorderQueryCatalogEntityData :
		IEntityData
	{
		/// <remarks>
		/// Catalog: 'SequenceRecorderCatalog' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ISequenceRecorderCatalog? Catalog
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelectedCategory: 'SequenceRecorderCatalogEntityType' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		SequenceRecorderCatalogEntityType SelectedCategory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
