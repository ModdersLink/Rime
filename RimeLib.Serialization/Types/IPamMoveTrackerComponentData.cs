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
	/// PamMoveTrackerComponentData, declared in Pamplona.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Pamplona.<br/>
	/// </remarks>
	public interface IPamMoveTrackerComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// AntBindings: 'PamMoveTrackerAntBinding' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// Default: { CurrentMove: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DamageType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MovePosition: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MoveNormal: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MovingSpeedXZ: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsInJumpState: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Pamplona.<br/>
		/// </remarks>
		IPamMoveTrackerAntBinding AntBindings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MoveTrackerAsset: 'AntRef' in Pamplona.<br/>
		/// Flags: Blittable in Pamplona.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Pamplona.<br/>
		/// </remarks>
		IAntRef MoveTrackerAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsInFlow: 'Boolean' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: false in Pamplona.<br/>
		/// </remarks>
		bool IsInFlow
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
