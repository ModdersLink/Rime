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
	/// AnimationSequenceData, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// </remarks>
	public interface IAnimationSequenceData :
		IEntityData
	{
		/// <remarks>
		/// Controller_Private: 'AntRef' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { AssetId: -1 } in NFS12.<br/>
		/// </remarks>
		IAntRef Controller_Private
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TrackIds: 'Int32[]' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IList<int> TrackIds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TeleportActorToStartPositions: 'Boolean[]' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IList<bool> TeleportActorToStartPositions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReplaceActorsControllerOnSequenceEnd: 'Boolean[]' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IList<bool> ReplaceActorsControllerOnSequenceEnd
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableCollisions: 'Boolean[]' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IList<bool> DisableCollisions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
