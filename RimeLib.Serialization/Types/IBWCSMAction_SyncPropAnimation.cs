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
	/// BWCSMAction_SyncPropAnimation, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IBWCSMAction_SyncPropAnimation :
		IBWCSMAction
	{
		/// <remarks>
		/// Entity: 'EntityProvider' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IEntityProvider? Entity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Controller: 'AntRef' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in DAI.<br/>
		/// </remarks>
		IAntRef Controller
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PropTimeValueGameState: 'AntRef' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in DAI.<br/>
		/// </remarks>
		IAntRef PropTimeValueGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreserveTransformOnStart: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: false in DAI.<br/>
		/// </remarks>
		bool PreserveTransformOnStart
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
