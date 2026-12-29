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
	/// SocketObjectData, declared in MOHW, NFS12, Venice.
	/// </summary>
	/// <remarks>
	/// Flags: Class in MOHW, NFS12, Venice.<br/>
	/// </remarks>
	public interface ISocketObjectData :
		ISocketObjectDataBase
	{
		/// <summary>
		/// The type of SocketObjectData.CustomizedMaterials, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IDataContainer?&gt;: 'DataContainer[]' from MOHW.<br/>
		/// IList&lt;ICustomizedMaterialData?&gt;: 'CustomizedMaterialData[]' from NFS12, Venice.<br/>
		/// </remarks>
		public union CustomizedMaterialsUnion(IList<IDataContainer?>, IList<ICustomizedMaterialData?>);

		/// <remarks>
		/// Asset1pGuid: 'Guid' in MOHW, NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, NFS12, Venice.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in NFS12, Venice.<br/>
		/// </remarks>
		Guid Asset1pGuid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Variation1pGuids: 'Guid[]' in MOHW, NFS12, Venice.<br/>
		/// Flags: none in MOHW, NFS12, Venice.<br/>
		/// </remarks>
		IList<Guid> Variation1pGuids
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Asset1pZoomGuid: 'Guid' in MOHW, NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, NFS12, Venice.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in NFS12, Venice.<br/>
		/// </remarks>
		Guid Asset1pZoomGuid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Variation1pZoomGuids: 'Guid[]' in MOHW, NFS12, Venice.<br/>
		/// Flags: none in MOHW, NFS12, Venice.<br/>
		/// </remarks>
		IList<Guid> Variation1pZoomGuids
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Asset3pGuid: 'Guid' in MOHW, NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, NFS12, Venice.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in NFS12, Venice.<br/>
		/// </remarks>
		Guid Asset3pGuid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Variation3pGuids: 'Guid[]' in MOHW, NFS12, Venice.<br/>
		/// Flags: none in MOHW, NFS12, Venice.<br/>
		/// </remarks>
		IList<Guid> Variation3pGuids
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CustomizedMaterials: 'DataContainer[]' in MOHW, 'CustomizedMaterialData[]' in NFS12, Venice.<br/>
		/// Flags: none in MOHW, NFS12, Venice.<br/>
		/// </remarks>
		CustomizedMaterialsUnion CustomizedMaterials
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
