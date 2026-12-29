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
	/// AnimatedSkeletonDatabase, declared in MOHW, NFS12, Venice.
	/// </summary>
	/// <remarks>
	/// Flags: Class in MOHW, NFS12, Venice.<br/>
	/// </remarks>
	public interface IAnimatedSkeletonDatabase :
		IDataContainer
	{
		/// <summary>
		/// The type of AnimatedSkeletonDatabase.Ragdolls, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IDataContainer?&gt;: 'DataContainer[]' from MOHW.<br/>
		/// IList&lt;IRagdollAsset?&gt;: 'RagdollAsset[]' from NFS12, Venice.<br/>
		/// </remarks>
		public union RagdollsUnion(IList<IDataContainer?>, IList<IRagdollAsset?>);

		/// <remarks>
		/// Ragdolls: 'DataContainer[]' in MOHW, 'RagdollAsset[]' in NFS12, Venice.<br/>
		/// Flags: none in MOHW, NFS12, Venice.<br/>
		/// </remarks>
		RagdollsUnion Ragdolls
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Items: 'AnimatedSkeletonDatabaseItem[]' in MOHW, NFS12, Venice.<br/>
		/// Flags: none in MOHW, NFS12, Venice.<br/>
		/// </remarks>
		IList<IAnimatedSkeletonDatabaseItem> Items
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
