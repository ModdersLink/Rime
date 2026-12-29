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
	/// AtgItem, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC26.<br/>
	/// </remarks>
	public interface IAtgItem :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// MeshMappings: 'AtgMeshMapping[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<IAtgMeshMapping> MeshMappings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ItemId: 'AtgItemId' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IAtgItemId? ItemId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ItemCategory: 'AtgItemCategory' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IAtgItemCategory? ItemCategory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ObjectName: 'CString' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// Default: "" in FC26.<br/>
		/// </remarks>
		string ObjectName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
