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
	/// DelMarWorldAreaAsset, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IDelMarWorldAreaAsset :
		IDataContainerPolicyAsset
	{
		/// <summary>
		/// The type of DelMarWorldAreaAsset.NeighborhoodId, which differs between games.
		/// </summary>
		/// <remarks>
		/// _type_0xbacedb93: '_type_0xbacedb93' from Dingo.<br/>
		/// _type_0xff6b3249: '_type_0xff6b3249' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union NeighborhoodIdUnion(_type_0xbacedb93, _type_0xff6b3249);

		/// <remarks>
		/// AreaKey: 'CString' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: "" in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		string AreaKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisplayName: 'CString' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: "" in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		string DisplayName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalizedDisplayName: 'CString' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: "" in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		string LocalizedDisplayName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NeighborhoodId: '_type_0xbacedb93' in Dingo, '_type_0xff6b3249' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		NeighborhoodIdUnion NeighborhoodId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WorldAreaType: 'WorldAreaType' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 2 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		WorldAreaType WorldAreaType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xdce185d9: 'UInt32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 30 in Dingo.<br/>
		/// </remarks>
		uint _field_0xdce185d9
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xb03aaa83: 'UInt32' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: 30 in Dingo_1.0.32.5.<br/>
		/// </remarks>
		uint _field_0xb03aaa83
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
