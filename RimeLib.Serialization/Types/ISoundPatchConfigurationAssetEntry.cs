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
	/// SoundPatchConfigurationAssetEntry, declared in MOHW, NFS12, Venice.
	/// </summary>
	/// <remarks>
	/// Flags: Class in MOHW, NFS12, Venice.<br/>
	/// </remarks>
	public interface ISoundPatchConfigurationAssetEntry :
		ISoundPatchConfigurationEntry,
		ISoundConfigurationEntry
	{
		/// <summary>
		/// The type of SoundPatchConfigurationAssetEntry.Value, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// IAsset?: 'Asset' from NFS12, Venice.<br/>
		/// </remarks>
		public union ValueUnion(IDataContainer?, IAsset?);

		/// <remarks>
		/// NameHash: 'UInt32' in MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, Venice.<br/>
		/// Default: 0 in Venice.<br/>
		/// </remarks>
		new uint NameHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Value: 'DataContainer' in MOHW, 'Asset' in NFS12, Venice.<br/>
		/// Flags: none in MOHW, NFS12, Venice.<br/>
		/// </remarks>
		ValueUnion Value
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
