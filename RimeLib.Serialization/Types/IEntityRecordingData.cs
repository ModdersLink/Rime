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
	/// EntityRecordingData, declared in NFS12, Venice.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12, Venice.<br/>
	/// </remarks>
	public interface IEntityRecordingData :
		IDataContainer
	{
		/// <remarks>
		/// EntityGuid: 'Guid' in NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12, Venice.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in NFS12, Venice.<br/>
		/// </remarks>
		Guid EntityGuid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Data: 'PropertyRecordingData[]' in NFS12, Venice.<br/>
		/// Flags: none in NFS12, Venice.<br/>
		/// </remarks>
		IList<IPropertyRecordingData?> Data
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
