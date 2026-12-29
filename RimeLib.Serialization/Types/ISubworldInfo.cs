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
	/// SubworldInfo, declared in Jupiter.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Jupiter.<br/>
	/// </remarks>
	public interface ISubworldInfo
	{
		/// <remarks>
		/// PrimarySubworldUri: 'CString' in Jupiter.<br/>
		/// Flags: LayoutImmutable in Jupiter.<br/>
		/// Default: "" in Jupiter.<br/>
		/// </remarks>
		string PrimarySubworldUri
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PrimarySubworldGuid: 'Guid' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Jupiter.<br/>
		/// </remarks>
		Guid PrimarySubworldGuid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SubworldPartitionGuids: 'Guid[]' in Jupiter.<br/>
		/// Flags: none in Jupiter.<br/>
		/// </remarks>
		IList<Guid> SubworldPartitionGuids
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VolumeDataPartitionUri: 'CString' in Jupiter.<br/>
		/// Flags: LayoutImmutable in Jupiter.<br/>
		/// Default: "" in Jupiter.<br/>
		/// </remarks>
		string VolumeDataPartitionUri
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VolumeDataGuids: 'Guid[]' in Jupiter.<br/>
		/// Flags: none in Jupiter.<br/>
		/// </remarks>
		IList<Guid> VolumeDataGuids
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
