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
	/// SoundStateEntityData, declared in MOHW, NFS12, Venice.
	/// </summary>
	/// <remarks>
	/// Flags: Class in MOHW, NFS12, Venice.<br/>
	/// </remarks>
	public interface ISoundStateEntityData :
		IEntityData
	{
		/// <summary>
		/// The type of SoundStateEntityData.SoundState, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// ISoundState?: 'SoundState' from NFS12, Venice.<br/>
		/// </remarks>
		public union SoundStateUnion(IDataContainer?, ISoundState?);

		/// <remarks>
		/// SoundState: 'DataContainer' in MOHW, 'SoundState' in NFS12, Venice.<br/>
		/// Flags: none in MOHW, NFS12, Venice.<br/>
		/// </remarks>
		SoundStateUnion SoundState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
