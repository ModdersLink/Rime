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
	/// AtgItemDatabase, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC26.<br/>
	/// </remarks>
	public interface IAtgItemDatabase :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// ZonesConfig: 'AtgZonesConfig' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IAtgZonesConfig? ZonesConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AtgItemCategories: 'AtgItemCategory[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<IAtgItemCategory?> AtgItemCategories
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AtgItems: 'AtgItem[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<IAtgItem?> AtgItems
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaterialCollections: 'AtgMaterialCollection[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<IAtgMaterialCollection?> MaterialCollections
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
