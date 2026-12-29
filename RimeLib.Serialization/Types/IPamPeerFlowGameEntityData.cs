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
	/// PamPeerFlowGameEntityData, declared in Pamplona.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Pamplona.<br/>
	/// </remarks>
	public interface IPamPeerFlowGameEntityData :
		IEntityData
	{
		/// <remarks>
		/// MoveEnumAsset: 'AntRef' in Pamplona.<br/>
		/// Flags: Blittable in Pamplona.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Pamplona.<br/>
		/// </remarks>
		IAntRef MoveEnumAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Moves: 'PamPeerFlowGameMoveInfo[]' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		IList<IPamPeerFlowGameMoveInfo> Moves
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InitialTimeToComplete: 'Float32' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: 10.0 in Pamplona.<br/>
		/// </remarks>
		float InitialTimeToComplete
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
